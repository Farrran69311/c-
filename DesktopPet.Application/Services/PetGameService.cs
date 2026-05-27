using DesktopPet.Application.Contracts;
using DesktopPet.Application.Models;
using DesktopPet.Core.Enums;
using DesktopPet.Core.Models;
using TaskProgressStatus = DesktopPet.Core.Enums.TaskStatus;

namespace DesktopPet.Application.Services;

public sealed class PetGameService
{
    private sealed record ShopCatalogItem(
        string ItemId,
        string Title,
        string Description,
        InventoryCategory Category,
        int CoinCost,
        int GemCost,
        int BundleQuantity,
        string AccentHex);

    private static readonly IReadOnlyList<PetActionViewModel> ActionCatalog =
    [
        new(PetActionType.FeedSnack, "喂点零食", "从背包里消耗零食，恢复饱腹和心情。", "#FF9B71", "食物 / 温暖反馈"),
        new(PetActionType.PlayMiniGame, "去玩小游戏", "快速赚金币、成长值和事件反馈。", "#2FB4A8", "街机收益"),
        new(PetActionType.CleanUp, "洗香香", "提升清洁度和健康状态。", "#64B6FF", "清洁 / 健康"),
        new(PetActionType.PowerNap, "打个盹", "恢复体力，顺便稳定当前情绪。", "#8EA6FF", "快速休息"),
        new(PetActionType.Cuddle, "摸摸抱抱", "稳定增加亲密值和少量快乐。", "#FF7D97", "贴贴加成"),
        new(PetActionType.DecorateCorner, "布置小窝", "花金币改善心情和长期成长氛围。", "#F7C65B", "金币换风格"),
        new(PetActionType.Heal, "健康补剂", "当健康偏低时使用恢复道具。", "#7CCB6B", "恢复稳定"),
        new(PetActionType.ClaimTaskReward, "领取任务奖励", "收取已完成的每日任务奖励。", "#A685FF", "任务结算")
    ];

    private static readonly IReadOnlyList<ShopCatalogItem> ShopCatalog =
    [
        new("berry-biscuit", "莓果饼干", "适合开局使用的软饼干，快速恢复饱腹。", InventoryCategory.Food, 8, 0, 2, "#FF9B71"),
        new("foam-kit", "泡泡清洁包", "带香香泡泡的清洁用品，能明显提高整洁度。", InventoryCategory.Cleanser, 12, 0, 1, "#64B6FF"),
        new("teddy-knot", "毛绒结玩具", "增强陪玩氛围的小玩具，也能让房间更有生活感。", InventoryCategory.Toy, 16, 0, 1, "#2FB4A8"),
        new("health-tonic", "健康补剂", "低健康时很好用的应急补剂。", InventoryCategory.Medicine, 20, 1, 1, "#7CCB6B"),
        new("lantern-ticket", "灯笼主题券", "用于未来解锁更多房间主题和装饰风格。", InventoryCategory.Ticket, 30, 1, 1, "#A685FF")
    ];

    private readonly IPetGameRepository _repository;
    private readonly Random _random = new();

    public PetGameService(IPetGameRepository repository)
    {
        _repository = repository;
    }

    private async Task<PetUniverseState> LoadMigratedUniverseAsync(CancellationToken cancellationToken)
    {
        var universe = await _repository.LoadUniverseAsync(cancellationToken);
        PetGameLocalizationMigrator.Apply(universe);
        return universe;
    }

    public async Task<PetDashboardState> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var universe = await LoadMigratedUniverseAsync(cancellationToken);
        var slot = GetActiveSlot(universe);
        EnsureSeededData(slot.Companion);
        ApplyLifecycle(slot.Companion, DateTimeOffset.UtcNow);
        EnsureDailyTasks(slot.Companion);
        slot.LastPlayedAtUtc = DateTimeOffset.UtcNow;

        await _repository.SaveUniverseAsync(universe, cancellationToken);
        return BuildDashboard(universe, slot.Companion);
    }

    public async Task<PetActionResult> PerformActionAsync(PetActionType action, CancellationToken cancellationToken = default)
    {
        var universe = await LoadMigratedUniverseAsync(cancellationToken);
        var slot = GetActiveSlot(universe);
        var pet = slot.Companion;

        EnsureSeededData(pet);
        ApplyLifecycle(pet, DateTimeOffset.UtcNow);
        EnsureDailyTasks(pet);

        var (feedback, outcome) = ApplyAction(pet, action);
        slot.LastPlayedAtUtc = DateTimeOffset.UtcNow;

        await _repository.SaveUniverseAsync(universe, cancellationToken);
        return new PetActionResult(BuildDashboard(universe, pet), feedback, outcome);
    }

    public async Task<PetDashboardState> SwitchSlotAsync(string slotId, CancellationToken cancellationToken = default)
    {
        var universe = await LoadMigratedUniverseAsync(cancellationToken);
        var slot = universe.Slots.FirstOrDefault(x => x.SlotId == slotId) ?? GetActiveSlot(universe);
        universe.ActiveSlotId = slot.SlotId;
        slot.LastPlayedAtUtc = DateTimeOffset.UtcNow;
        EnsureSeededData(slot.Companion);
        EnsureDailyTasks(slot.Companion);
        ApplyLifecycle(slot.Companion, DateTimeOffset.UtcNow);

        await _repository.SaveUniverseAsync(universe, cancellationToken);
        return BuildDashboard(universe, slot.Companion);
    }

    public async Task<PetDashboardState> CreateSlotAsync(string? slotName = null, CancellationToken cancellationToken = default)
    {
        var universe = await LoadMigratedUniverseAsync(cancellationToken);
        var palette =
            new[]
            {
                "#F08A5D",
                "#2DAA9E",
                "#6C8EAD",
                "#A685FF"
            };

        var accent = palette[_random.Next(palette.Length)];
        var newSlot = new PetSaveSlot
        {
            SlotName = string.IsNullOrWhiteSpace(slotName) ? $"新档案 {universe.Slots.Count + 1}" : slotName.Trim(),
            AccentHex = accent,
            CoverNote = "一个全新的本地存档，适合从头慢慢养。",
            Companion = PetCompanion.CreateDefault()
        };

        newSlot.Companion.Name = PickPetName(universe.Slots.Count);
        newSlot.Companion.CurrentTheme = "纸灯小阁楼";
        SeedCompanion(newSlot.Companion);

        universe.Slots.Add(newSlot);
        universe.ActiveSlotId = newSlot.SlotId;

        await _repository.SaveUniverseAsync(universe, cancellationToken);
        return BuildDashboard(universe, newSlot.Companion);
    }

    public async Task<PetActionResult> PlayMiniGameAsync(MiniGameType gameType, int score, CancellationToken cancellationToken = default)
    {
        var universe = await LoadMigratedUniverseAsync(cancellationToken);
        var slot = GetActiveSlot(universe);
        var pet = slot.Companion;

        EnsureSeededData(pet);
        ApplyLifecycle(pet, DateTimeOffset.UtcNow);
        EnsureDailyTasks(pet);

        score = Math.Max(0, score);
        var coinsEarned = 8 + (score / 12);
        var growthEarned = 4 + (score / 20d);
        var moodBonus = Math.Min(18, 4 + (score / 10));

        pet.Coins += coinsEarned;
        pet.Growth += growthEarned;
        pet.Happiness += moodBonus;
        pet.Affection += 5;
        pet.Energy -= 8;
        pet.Fullness -= 4;

        IncrementTask(pet, "play_once", 1);
        IncrementTask(pet, "earn_coins", coinsEarned);

        var record = pet.MiniGameRecords.FirstOrDefault(x => x.GameType == gameType);
        if (record is null)
        {
            record = new MiniGameRecord { GameType = gameType };
            pet.MiniGameRecords.Add(record);
        }

        record.SessionsPlayed += 1;
        record.LastPlayedUtc = DateTimeOffset.UtcNow;
        record.HighScore = Math.Max(record.HighScore, score);

        var feedback = $"{GetMiniGameLabel(gameType)}结束，得分 {score}，获得 {coinsEarned} 金币。";
        PushEvent(pet, EventCategory.Reward, "小游戏结算", feedback);
        FinalizePetState(pet);
        slot.LastPlayedAtUtc = DateTimeOffset.UtcNow;

        await _repository.SaveUniverseAsync(universe, cancellationToken);
        return new PetActionResult(BuildDashboard(universe, pet), feedback, ActionOutcomeType.Success);
    }

    public async Task<PetActionResult> BuyShopItemAsync(string itemId, CancellationToken cancellationToken = default)
    {
        var universe = await LoadMigratedUniverseAsync(cancellationToken);
        var slot = GetActiveSlot(universe);
        var pet = slot.Companion;

        EnsureSeededData(pet);
        ApplyLifecycle(pet, DateTimeOffset.UtcNow);
        EnsureDailyTasks(pet);

        var catalogItem = ShopCatalog.FirstOrDefault(x => x.ItemId == itemId);
        if (catalogItem is null)
        {
            return new PetActionResult(BuildDashboard(universe, pet), "这个商品当前不存在。", ActionOutcomeType.Warning);
        }

        if (pet.Coins < catalogItem.CoinCost || pet.Gems < catalogItem.GemCost)
        {
            return new PetActionResult(BuildDashboard(universe, pet), "金币或宝石不够，暂时买不了。", ActionOutcomeType.Warning);
        }

        pet.Coins -= catalogItem.CoinCost;
        pet.Gems -= catalogItem.GemCost;

        var existing = pet.Inventory.FirstOrDefault(x => x.ItemId == catalogItem.ItemId);
        if (existing is null)
        {
            pet.Inventory.Add(
                new InventoryItemState
                {
                    ItemId = catalogItem.ItemId,
                    Title = catalogItem.Title,
                    Category = catalogItem.Category,
                    Quantity = catalogItem.BundleQuantity,
                    AccentHex = catalogItem.AccentHex,
                    Description = catalogItem.Description
                });
        }
        else
        {
            existing.Quantity += catalogItem.BundleQuantity;
        }

        pet.Happiness += 2;
        FinalizePetState(pet);
        slot.LastPlayedAtUtc = DateTimeOffset.UtcNow;

        var feedback = $"已购买 {catalogItem.Title} x{catalogItem.BundleQuantity}。";
        PushEvent(pet, EventCategory.Reward, "商店购买", feedback);

        await _repository.SaveUniverseAsync(universe, cancellationToken);
        return new PetActionResult(BuildDashboard(universe, pet), feedback, ActionOutcomeType.Success);
    }

    public async Task<PetActionResult> RenamePetAsync(string newName, CancellationToken cancellationToken = default)
    {
        var trimmed = (newName ?? string.Empty).Trim();
        if (trimmed.Length < 2)
        {
            var dashboard = await GetDashboardAsync(cancellationToken);
            return new PetActionResult(dashboard, "宠物名字至少要 2 个字符。", ActionOutcomeType.Warning);
        }

        var universe = await LoadMigratedUniverseAsync(cancellationToken);
        var slot = GetActiveSlot(universe);
        var pet = slot.Companion;

        EnsureSeededData(pet);
        pet.Name = trimmed.Length > 18 ? trimmed[..18] : trimmed;
        pet.LastStoryBeat = $"{pet.Name}试着念了念新名字，看起来挺喜欢。";
        PushEvent(pet, EventCategory.Story, "名字更新", $"当前存档里的宠物现在叫做 {pet.Name}。");
        slot.LastPlayedAtUtc = DateTimeOffset.UtcNow;

        await _repository.SaveUniverseAsync(universe, cancellationToken);
        return new PetActionResult(BuildDashboard(universe, pet), "新名字已经保存到本地存档。", ActionOutcomeType.Success);
    }

    public async Task<PetActionResult> UseInventoryItemAsync(string itemId, CancellationToken cancellationToken = default)
    {
        var universe = await LoadMigratedUniverseAsync(cancellationToken);
        var slot = GetActiveSlot(universe);
        var pet = slot.Companion;

        EnsureSeededData(pet);
        ApplyLifecycle(pet, DateTimeOffset.UtcNow);
        EnsureDailyTasks(pet);

        var result = itemId switch
        {
            "berry-biscuit" => FeedSnack(pet),
            "foam-kit" => CleanUp(pet),
            "teddy-knot" => UseToy(pet),
            "health-tonic" => Heal(pet),
            "lantern-ticket" => UseThemeTicket(pet),
            _ => ("这个物品当前还没有可用行为。", ActionOutcomeType.Info)
        };

        slot.LastPlayedAtUtc = DateTimeOffset.UtcNow;

        await _repository.SaveUniverseAsync(universe, cancellationToken);
        return new PetActionResult(BuildDashboard(universe, pet), result.Item1, result.Item2);
    }

    private static void SeedCompanion(PetCompanion pet)
    {
        pet.Inventory =
        [
            new InventoryItemState
            {
                ItemId = "berry-biscuit",
                Title = "莓果饼干",
                Category = InventoryCategory.Food,
                Quantity = 4,
                AccentHex = "#FF9B71",
                Description = "适合初期使用的柔软零食，能恢复饱腹。"
            },
            new InventoryItemState
            {
                ItemId = "foam-kit",
                Title = "泡泡清洁包",
                Category = InventoryCategory.Cleanser,
                Quantity = 2,
                AccentHex = "#64B6FF",
                Description = "让宠物重新变香变整洁。"
            },
            new InventoryItemState
            {
                ItemId = "teddy-knot",
                Title = "毛绒结玩具",
                Category = InventoryCategory.Toy,
                Quantity = 1,
                AccentHex = "#2FB4A8",
                Description = "适合陪玩和营造小窝气氛的玩具。"
            },
            new InventoryItemState
            {
                ItemId = "health-tonic",
                Title = "健康补剂",
                Category = InventoryCategory.Medicine,
                Quantity = 1,
                AccentHex = "#7CCB6B",
                Description = "在状态不好时使用的应急恢复品。"
            }
        ];

        pet.EventLog =
        [
            new EventLogEntry
            {
                Category = EventCategory.Story,
                Title = "搬进桌面",
                Description = "它正式把你的桌面角落当成了自己的新小窝。",
                HappenedAtUtc = DateTimeOffset.UtcNow
            }
        ];

        pet.MiniGameRecords =
        [
            new MiniGameRecord { GameType = MiniGameType.SnackCatch },
            new MiniGameRecord { GameType = MiniGameType.RhythmTap },
            new MiniGameRecord { GameType = MiniGameType.MemoryFlip }
        ];

        EnsureDailyTasks(pet);
    }

    private static void EnsureSeededData(PetCompanion pet)
    {
        if (pet.Inventory.Count == 0 || pet.MiniGameRecords.Count == 0 || pet.EventLog.Count == 0)
        {
            SeedCompanion(pet);
            return;
        }

        if (pet.MiniGameRecords.All(x => x.GameType != MiniGameType.SnackCatch))
        {
            pet.MiniGameRecords.Add(new MiniGameRecord { GameType = MiniGameType.SnackCatch });
        }

        if (pet.MiniGameRecords.All(x => x.GameType != MiniGameType.RhythmTap))
        {
            pet.MiniGameRecords.Add(new MiniGameRecord { GameType = MiniGameType.RhythmTap });
        }

        if (pet.MiniGameRecords.All(x => x.GameType != MiniGameType.MemoryFlip))
        {
            pet.MiniGameRecords.Add(new MiniGameRecord { GameType = MiniGameType.MemoryFlip });
        }
    }

    private static PetSaveSlot GetActiveSlot(PetUniverseState universe)
    {
        if (universe.Slots.Count == 0)
        {
            var fallback = PetUniverseState.CreateDefault();
            universe.ActiveSlotId = fallback.ActiveSlotId;
            universe.Slots = fallback.Slots;
        }

        return universe.Slots.FirstOrDefault(x => x.SlotId == universe.ActiveSlotId) ?? universe.Slots[0];
    }

    private void ApplyLifecycle(PetCompanion pet, DateTimeOffset nowUtc)
    {
        UpdateDailyStreak(pet, nowUtc);

        var elapsedMinutes = Math.Clamp((nowUtc - pet.LastUpdatedUtc).TotalMinutes, 0d, 720d);
        if (elapsedMinutes < 0.25d)
        {
            FinalizePetState(pet);
            pet.LastUpdatedUtc = nowUtc;
            return;
        }

        pet.Fullness -= elapsedMinutes * 0.11d;
        pet.Happiness -= elapsedMinutes * 0.07d;
        pet.Energy -= elapsedMinutes * 0.08d;
        pet.Hygiene -= elapsedMinutes * 0.05d;
        pet.Affection -= elapsedMinutes * 0.018d;

        if (pet.Fullness < 30)
        {
            pet.Health -= elapsedMinutes * 0.05d;
        }

        if (pet.Hygiene < 25)
        {
            pet.Health -= elapsedMinutes * 0.05d;
        }

        if (pet.Energy < 22)
        {
            pet.Happiness -= elapsedMinutes * 0.05d;
        }

        if (pet.Fullness > 70 && pet.Happiness > 70 && pet.Hygiene > 65)
        {
            pet.Growth += elapsedMinutes * 0.03d;
        }

        if (elapsedMinutes > 40d && _random.NextDouble() < 0.16d)
        {
            PushEvent(
                pet,
                EventCategory.Routine,
                "桌面闲逛",
                "它在你的图标之间转了好几圈，看起来对整个桌面都充满兴趣。");
        }

        pet.LastUpdatedUtc = nowUtc;
        FinalizePetState(pet);
    }

    private static void UpdateDailyStreak(PetCompanion pet, DateTimeOffset nowUtc)
    {
        var today = DateOnly.FromDateTime(nowUtc.UtcDateTime);
        if (today == pet.LastCareDay)
        {
            return;
        }

        pet.StreakDays = today == pet.LastCareDay.AddDays(1) ? pet.StreakDays + 1 : 1;
        pet.Coins += 18;
        pet.Gems += pet.StreakDays % 5 == 0 ? 1 : 0;
        pet.LastCareDay = today;
        pet.LastStoryBeat = "新的一天开始了，它绕着桌面边缘慢悠悠地转了一圈来打招呼。";
        PushEvent(pet, EventCategory.Routine, "新的一天", "新的每日奖励已经加入本地存档。");
        EnsureDailyTasks(pet, forceReset: true);
    }

    private (string Feedback, ActionOutcomeType OutcomeType) ApplyAction(PetCompanion pet, PetActionType action)
    {
        return action switch
        {
            PetActionType.FeedSnack => FeedSnack(pet),
            PetActionType.PlayMiniGame => StartMiniGamePrompt(pet),
            PetActionType.CleanUp => CleanUp(pet),
            PetActionType.PowerNap => PowerNap(pet),
            PetActionType.Cuddle => Cuddle(pet),
            PetActionType.DecorateCorner => DecorateCorner(pet),
            PetActionType.Heal => Heal(pet),
            PetActionType.ClaimTaskReward => ClaimTaskReward(pet),
            _ => ("它歪着头看了你一眼，像是在等更明确的指令。", ActionOutcomeType.Info)
        };
    }

    private (string Feedback, ActionOutcomeType OutcomeType) FeedSnack(PetCompanion pet)
    {
        var snack = FindInventoryItem(pet, "berry-biscuit");
        if (snack is null || snack.Quantity <= 0)
        {
            return ("莓果饼干已经用完了，先去温馨商店补货吧。", ActionOutcomeType.Warning);
        }

        snack.Quantity -= 1;
        pet.Fullness += 18;
        pet.Happiness += 6;
        pet.Health += 3;
        pet.Growth += 6;
        pet.Coins += 1;
        IncrementTask(pet, "feed_twice", 1);
        FinalizePetState(pet);

        var feedback = "它把饼干抱在怀里认真啃完，连尾巴都跟着轻轻晃了起来。";
        PushEvent(pet, EventCategory.Story, "零食时间", feedback);
        return (feedback, ActionOutcomeType.Success);
    }

    private (string Feedback, ActionOutcomeType OutcomeType) StartMiniGamePrompt(PetCompanion pet)
    {
        pet.LastStoryBeat = "它原地蹦了两下，明显已经准备好去玩一局小游戏。";
        PushEvent(pet, EventCategory.Story, "想玩游戏", "小游戏入口已经准备好，可以直接开始。");
        return ("打开小游戏面板并提交分数，就能把陪玩收益转回养成循环。", ActionOutcomeType.Info);
    }

    private (string Feedback, ActionOutcomeType OutcomeType) CleanUp(PetCompanion pet)
    {
        var cleanser = FindInventoryItem(pet, "foam-kit");
        if (cleanser is null || cleanser.Quantity <= 0)
        {
            return ("泡泡清洁包已经没有了，可以去商店买一个，或者等任务奖励。", ActionOutcomeType.Warning);
        }

        cleanser.Quantity -= 1;
        pet.Hygiene += 24;
        pet.Health += 8;
        pet.Happiness += 5;
        pet.Affection += 3;
        IncrementTask(pet, "clean_once", 1);
        FinalizePetState(pet);

        var feedback = "洗香香之后整只都蓬松了，连精神都明显亮起来了。";
        PushEvent(pet, EventCategory.Routine, "清洁完成", feedback);
        return (feedback, ActionOutcomeType.Success);
    }

    private (string Feedback, ActionOutcomeType OutcomeType) PowerNap(PetCompanion pet)
    {
        pet.Energy += 26;
        pet.Health += 4;
        pet.Fullness -= 4;
        pet.Happiness += 2;
        FinalizePetState(pet);

        var feedback = "它抱着软垫打了个盹，醒来时连眼神都更有神采了。";
        PushEvent(pet, EventCategory.Routine, "小睡片刻", feedback);
        return (feedback, ActionOutcomeType.Success);
    }

    private (string Feedback, ActionOutcomeType OutcomeType) Cuddle(PetCompanion pet)
    {
        pet.Affection += 10;
        pet.Happiness += 9;
        pet.Growth += 4;
        pet.Energy -= 2;
        IncrementTask(pet, "cuddle_twice", 1);
        FinalizePetState(pet);

        var feedback = "它整只靠了过来蹭了蹭你，看起来已经完全放松下来了。";
        PushEvent(pet, EventCategory.Story, "贴贴成功", feedback);
        return (feedback, ActionOutcomeType.Success);
    }

    private (string Feedback, ActionOutcomeType OutcomeType) UseToy(PetCompanion pet)
    {
        var toy = FindInventoryItem(pet, "teddy-knot");
        if (toy is null || toy.Quantity <= 0)
        {
            return ("背包里已经没有毛绒玩具了。", ActionOutcomeType.Warning);
        }

        toy.Quantity -= 1;
        pet.Happiness += 12;
        pet.Affection += 8;
        pet.Growth += 5;
        pet.Energy -= 3;
        IncrementTask(pet, "cuddle_twice", 1);
        FinalizePetState(pet);

        var feedback = "它抱着玩具在桌面边上转了一圈，情绪明显好了很多。";
        PushEvent(pet, EventCategory.Story, "陪玩时刻", feedback);
        return (feedback, ActionOutcomeType.Success);
    }

    private (string Feedback, ActionOutcomeType OutcomeType) DecorateCorner(PetCompanion pet)
    {
        if (pet.Coins < 12)
        {
            return ("布置小窝需要 12 金币，先去玩一局小游戏或者领任务奖励吧。", ActionOutcomeType.Warning);
        }

        pet.Coins -= 12;
        pet.Happiness += 12;
        pet.Affection += 5;
        pet.Growth += 6;
        pet.Hygiene += 3;
        pet.CurrentTheme = PickNextTheme(pet.CurrentTheme);
        FinalizePetState(pet);

        var feedback = $"新的小窝主题已解锁：{pet.CurrentTheme}。它马上在新布置里开心打滚。";
        PushEvent(pet, EventCategory.Reward, "小窝升级", feedback);
        return (feedback, ActionOutcomeType.Success);
    }

    private (string Feedback, ActionOutcomeType OutcomeType) Heal(PetCompanion pet)
    {
        var tonic = FindInventoryItem(pet, "health-tonic");
        if (tonic is null || tonic.Quantity <= 0)
        {
            return ("背包里已经没有健康补剂了。", ActionOutcomeType.Warning);
        }

        tonic.Quantity -= 1;
        pet.Health += 20;
        pet.Happiness += 4;
        pet.Energy += 4;
        FinalizePetState(pet);

        var feedback = "补剂很快生效了，它的动作和表情都明显放松了下来。";
        PushEvent(pet, EventCategory.Warning, "使用恢复道具", feedback);
        return (feedback, ActionOutcomeType.Success);
    }

    private (string Feedback, ActionOutcomeType OutcomeType) UseThemeTicket(PetCompanion pet)
    {
        var ticket = FindInventoryItem(pet, "lantern-ticket");
        if (ticket is null || ticket.Quantity <= 0)
        {
            return ("背包里已经没有主题券了。", ActionOutcomeType.Warning);
        }

        ticket.Quantity -= 1;
        pet.CurrentTheme = PickNextTheme(pet.CurrentTheme);
        pet.Happiness += 10;
        pet.Affection += 4;
        FinalizePetState(pet);

        var feedback = $"主题券生效了，新的小窝主题变成了 {pet.CurrentTheme}。";
        PushEvent(pet, EventCategory.Reward, "主题切换", feedback);
        return (feedback, ActionOutcomeType.Success);
    }

    private (string Feedback, ActionOutcomeType OutcomeType) ClaimTaskReward(PetCompanion pet)
    {
        var readyTasks = pet.DailyTasks.Where(x => x.Status == TaskProgressStatus.ReadyToClaim).ToList();
        if (readyTasks.Count == 0)
        {
            return ("当前还没有可领取的每日任务奖励。", ActionOutcomeType.Info);
        }

        var totalCoins = 0;
        var totalGems = 0;

        foreach (var task in readyTasks)
        {
            task.Status = TaskProgressStatus.Claimed;
            totalCoins += task.CoinReward;
            totalGems += task.GemReward;
        }

        pet.Coins += totalCoins;
        pet.Gems += totalGems;
        pet.Happiness += 6;
        FinalizePetState(pet);

        var feedback = $"已领取每日奖励：+{totalCoins} 金币，+{totalGems} 宝石。";
        PushEvent(pet, EventCategory.Reward, "每日奖励到账", feedback);
        return (feedback, ActionOutcomeType.Success);
    }

    private static InventoryItemState? FindInventoryItem(PetCompanion pet, string itemId)
    {
        return pet.Inventory.FirstOrDefault(x => x.ItemId == itemId);
    }

    private static void EnsureDailyTasks(PetCompanion pet, bool forceReset = false)
    {
        if (pet.DailyTasks.Count > 0 && !forceReset)
        {
            return;
        }

        pet.DailyTasks =
        [
            new TaskProgressState
            {
                TaskId = "feed_twice",
                Title = "零食小日常",
                Description = "今天喂食两次。",
                Target = 2,
                CoinReward = 20,
                GemReward = 1,
                Status = TaskProgressStatus.InProgress
            },
            new TaskProgressState
            {
                TaskId = "clean_once",
                Title = "亮晶晶毛发",
                Description = "完成一次清洁。",
                Target = 1,
                CoinReward = 14,
                GemReward = 0,
                Status = TaskProgressStatus.InProgress
            },
            new TaskProgressState
            {
                TaskId = "play_once",
                Title = "今日街机签到",
                Description = "完成一次小游戏。",
                Target = 1,
                CoinReward = 18,
                GemReward = 0,
                Status = TaskProgressStatus.InProgress
            },
            new TaskProgressState
            {
                TaskId = "earn_coins",
                Title = "零钱叮当响",
                Description = "一天内累计赚到 40 金币。",
                Target = 40,
                CoinReward = 28,
                GemReward = 1,
                Status = TaskProgressStatus.InProgress
            },
            new TaskProgressState
            {
                TaskId = "cuddle_twice",
                Title = "亲密贴贴",
                Description = "摸摸抱抱两次。",
                Target = 2,
                CoinReward = 16,
                GemReward = 0,
                Status = TaskProgressStatus.InProgress
            }
        ];
    }

    private static void IncrementTask(PetCompanion pet, string taskId, int amount)
    {
        var task = pet.DailyTasks.FirstOrDefault(x => x.TaskId == taskId);
        if (task is null || task.Status == TaskProgressStatus.Claimed)
        {
            return;
        }

        task.Current = Math.Min(task.Target, task.Current + amount);
        if (task.Current >= task.Target)
        {
            task.Status = TaskProgressStatus.ReadyToClaim;
        }
    }

    private static void FinalizePetState(PetCompanion pet)
    {
        pet.Fullness = ClampStat(pet.Fullness);
        pet.Happiness = ClampStat(pet.Happiness);
        pet.Energy = ClampStat(pet.Energy);
        pet.Hygiene = ClampStat(pet.Hygiene);
        pet.Health = ClampStat(pet.Health);
        pet.Affection = ClampStat(pet.Affection);
        pet.Growth = Math.Clamp(Math.Round(pet.Growth, 1), 0d, 560d);

        pet.Stage = ResolveStage(pet.Growth);
        pet.Mood = ResolveMood(pet);

        pet.Inventory = pet.Inventory.Where(x => x.Quantity > 0).ToList();
        pet.EventLog = pet.EventLog.OrderByDescending(x => x.HappenedAtUtc).Take(18).ToList();
    }

    private static void PushEvent(PetCompanion pet, EventCategory category, string title, string description)
    {
        pet.EventLog.Insert(
            0,
            new EventLogEntry
            {
                Category = category,
                Title = title,
                Description = description,
                HappenedAtUtc = DateTimeOffset.UtcNow
            });
    }

    private static double ClampStat(double value)
    {
        return Math.Clamp(Math.Round(value, 1), 0d, 100d);
    }

    private static PetStage ResolveStage(double growth)
    {
        return growth switch
        {
            < 120d => PetStage.Seedling,
            < 260d => PetStage.Adventurer,
            < 420d => PetStage.Starlight,
            _ => PetStage.Celestial
        };
    }

    private static PetMood ResolveMood(PetCompanion pet)
    {
        var average = (pet.Fullness + pet.Happiness + pet.Energy + pet.Hygiene + pet.Health + pet.Affection) / 6d;

        if (pet.Health < 32 || pet.Happiness < 25)
        {
            return PetMood.Frazzled;
        }

        if (pet.Energy < 25)
        {
            return PetMood.Sleepy;
        }

        if (pet.Fullness < 28 || pet.Hygiene < 24)
        {
            return PetMood.Gloomy;
        }

        if (average >= 84)
        {
            return PetMood.Sparkly;
        }

        if (average >= 68)
        {
            return PetMood.Cozy;
        }

        return PetMood.Curious;
    }

    private static PetDashboardState BuildDashboard(PetUniverseState universe, PetCompanion pet)
    {
        var slot = universe.Slots.First(x => x.Companion.Id == pet.Id);
        var (stageStart, stageEnd) = GetStageBounds(pet.Stage);
        var stageProgress = stageEnd <= stageStart
            ? 1d
            : Math.Clamp((pet.Growth - stageStart) / (stageEnd - stageStart), 0d, 1d);

        var stats = new List<PetStatViewModel>
        {
            CreateStat("fullness", "饱腹", pet.Fullness, "#FF9B71"),
            CreateStat("happiness", "快乐", pet.Happiness, "#2FB4A8"),
            CreateStat("energy", "体力", pet.Energy, "#8EA6FF"),
            CreateStat("hygiene", "清洁", pet.Hygiene, "#64B6FF"),
            CreateStat("health", "健康", pet.Health, "#78C97B"),
            CreateStat("affection", "亲密", pet.Affection, "#FF7D97")
        };

        return new PetDashboardState(
            slot.SlotId,
            slot.SlotName,
            slot.AccentHex,
            pet.Name,
            pet.SpeciesTitle,
            pet.Mood,
            pet.Stage,
            GetMoodLabel(pet.Mood),
            GetStageLabel(pet.Stage),
            GetTagline(pet),
            GetStatusHeadline(pet),
            GetAmbientHint(pet),
            GetAccentHex(pet.Mood),
            pet.Coins,
            pet.Gems,
            pet.StreakDays,
            pet.Growth,
            Math.Round(stageProgress, 2),
            pet.CurrentTheme,
            pet.LastStoryBeat,
            TimeZoneInfo.ConvertTime(pet.LastUpdatedUtc, TimeZoneInfo.Local),
            BuildDailyFocus(pet, stats),
            stats,
            ActionCatalog,
            pet.Inventory.Select(ToInventoryView).ToList(),
            BuildShop(),
            pet.DailyTasks.Select(ToTaskView).ToList(),
            pet.EventLog.Select(ToEventView).ToList(),
            BuildMiniGames(pet),
            universe.Slots.Select(s => ToSaveSlotView(s, universe.ActiveSlotId)).ToList());
    }

    private static IReadOnlyList<ShopItemViewModel> BuildShop()
    {
        return ShopCatalog.Select(
            item => new ShopItemViewModel(
                item.ItemId,
                item.Title,
                item.Description,
                GetInventoryCategoryLabel(item.Category),
                item.AccentHex,
                item.CoinCost,
                item.GemCost,
                item.BundleQuantity)).ToList();
    }

    private static InventoryItemViewModel ToInventoryView(InventoryItemState item)
    {
        return new InventoryItemViewModel(
            item.ItemId,
            item.Title,
            GetInventoryCategoryLabel(item.Category),
            item.Description,
            item.Quantity,
            item.AccentHex);
    }

    private static TaskCardViewModel ToTaskView(TaskProgressState task)
    {
        return new TaskCardViewModel(
            task.TaskId,
            task.Title,
            task.Description,
            task.Current,
            task.Target,
            $"{task.Current}/{task.Target}",
            task.Status == TaskProgressStatus.ReadyToClaim,
            task.Status == TaskProgressStatus.Claimed,
            $"+{task.CoinReward} 金币  +{task.GemReward} 宝石");
    }

    private static EventLogViewModel ToEventView(EventLogEntry entry)
    {
        return new EventLogViewModel(
            entry.Title,
            entry.Description,
            GetEventCategoryLabel(entry.Category),
            GetEventAccent(entry.Category),
            TimeZoneInfo.ConvertTime(entry.HappenedAtUtc, TimeZoneInfo.Local).ToString("MM-dd HH:mm"));
    }

    private static IReadOnlyList<MiniGameSummaryViewModel> BuildMiniGames(PetCompanion pet)
    {
        var records = pet.MiniGameRecords.ToDictionary(x => x.GameType, x => x);

        return
        [
            BuildMiniGameView(MiniGameType.SnackCatch, "接零食", "在规定时间内尽量点中掉落的零食。", "#FF9B71", records),
            BuildMiniGameView(MiniGameType.RhythmTap, "节奏点点", "在节奏点附近点击，打出更高连击。", "#2FB4A8", records),
            BuildMiniGameView(MiniGameType.MemoryFlip, "记忆翻翻", "记住图案位置，用更少翻牌次数完成配对。", "#A685FF", records)
        ];
    }

    private static MiniGameSummaryViewModel BuildMiniGameView(
        MiniGameType gameType,
        string title,
        string description,
        string accentHex,
        IReadOnlyDictionary<MiniGameType, MiniGameRecord> records)
    {
        records.TryGetValue(gameType, out var record);
        return new MiniGameSummaryViewModel(
            gameType.ToString(),
            title,
            description,
            accentHex,
            record?.HighScore ?? 0,
            record?.SessionsPlayed ?? 0,
            "分数越高，结算时获得的金币就越多。");
    }

    private static SaveSlotViewModel ToSaveSlotView(PetSaveSlot slot, string activeSlotId)
    {
        return new SaveSlotViewModel(
            slot.SlotId,
            slot.SlotName,
            slot.AccentHex,
            slot.CoverNote,
            slot.Companion.Name,
            GetStageLabel(slot.Companion.Stage),
            GetMoodLabel(slot.Companion.Mood),
            slot.SlotId == activeSlotId,
            TimeZoneInfo.ConvertTime(slot.LastPlayedAtUtc, TimeZoneInfo.Local).ToString("MM-dd HH:mm"));
    }

    private static PetStatViewModel CreateStat(string key, string label, double value, string accentHex)
    {
        var roundedValue = (int)Math.Round(value);
        var hint = roundedValue switch
        {
            >= 85 => "状态非常稳，现在最适合继续叠成长收益。",
            >= 70 => "处在健康区间，适合轻度互动和稳定养成。",
            >= 45 => "已经开始下滑，最好尽快照顾一下。",
            >= 25 => "明显偏低，建议优先补这一项。",
            _ => "已经危险，马上处理最划算。"
        };

        return new PetStatViewModel(key, label, roundedValue, hint, accentHex);
    }

    private static IReadOnlyList<string> BuildDailyFocus(PetCompanion pet, IReadOnlyList<PetStatViewModel> stats)
    {
        var lowestStat = stats.OrderBy(stat => stat.Value).First();
        var stageMoment = pet.Stage switch
        {
            PetStage.Seedling => "萌芽期更适合频繁但轻量的互动，不用一次投入太多资源。",
            PetStage.Adventurer => "探索期最适合把小游戏收益正式接入成长循环。",
            PetStage.Starlight => "星光期是剧情、事件和主题装饰最有价值的阶段。",
            _ => "幻彩期更偏收藏和长期陪伴，适合追求完整度。"
        };

        return
        [
            $"先补最低的一项：{lowestStat.Label} 当前只有 {lowestStat.Value}%。",
            stageMoment,
            "当前推荐顺序：喂食 -> 小游戏 -> 清洁 -> 贴贴 -> 领奖励。"
        ];
    }

    private static (double Start, double End) GetStageBounds(PetStage stage)
    {
        return stage switch
        {
            PetStage.Seedling => (0d, 120d),
            PetStage.Adventurer => (120d, 260d),
            PetStage.Starlight => (260d, 420d),
            _ => (420d, 560d)
        };
    }

    private static string GetMoodLabel(PetMood mood)
    {
        return mood switch
        {
            PetMood.Sparkly => "闪闪发亮",
            PetMood.Cozy => "软乎乎",
            PetMood.Curious => "好奇探头",
            PetMood.Sleepy => "困呼呼",
            PetMood.Gloomy => "有点蔫",
            _ => "手忙脚乱"
        };
    }

    private static string GetStageLabel(PetStage stage)
    {
        return stage switch
        {
            PetStage.Seedling => "萌芽期",
            PetStage.Adventurer => "探索期",
            PetStage.Starlight => "星光期",
            _ => "幻彩期"
        };
    }

    private static string GetAccentHex(PetMood mood)
    {
        return mood switch
        {
            PetMood.Sparkly => "#F08A5D",
            PetMood.Cozy => "#F6B94C",
            PetMood.Curious => "#2DAA9E",
            PetMood.Sleepy => "#6C8EAD",
            PetMood.Gloomy => "#758091",
            _ => "#D95D5D"
        };
    }

    private static string GetTagline(PetCompanion pet)
    {
        return pet.Stage switch
        {
            PetStage.Seedling => "现在最重要的是让陪伴反馈清晰、柔和、容易反复体验。",
            PetStage.Adventurer => "这一阶段已经形成完整循环：任务、背包、商店和小游戏都能接上成长。",
            PetStage.Starlight => "中后期适合扩展剧情、事件、房间主题和可收集内容。",
            _ => "终阶段更适合做长期陪伴、主题化收集和完成度玩法。"
        };
    }

    private static string GetStatusHeadline(PetCompanion pet)
    {
        if (pet.Health < 35)
        {
            return "健康状态偏低，建议先恢复，再做别的互动。";
        }

        if (pet.Fullness < 30)
        {
            return "先把肚子填饱，后面的互动收益会更稳。";
        }

        if (pet.Energy < 28)
        {
            return "体力下降得有点快，先安排一会儿小睡更划算。";
        }

        if (pet.Hygiene < 28)
        {
            return "清洁度已经在拖后腿了，先洗香香比较值。";
        }

        if (pet.Affection < 42)
        {
            return "亲密度还有空间，多摸摸和陪玩会很赚。";
        }

        return "整体状态很健康，现在最适合叠成长和金币收益。";
    }

    private static string GetAmbientHint(PetCompanion pet)
    {
        return pet.Mood switch
        {
            PetMood.Sparkly => "它现在反应特别积极，很适合做更夸张的动作和庆祝反馈。",
            PetMood.Cozy => "这种软乎乎的状态最适合轻互动，哪怕只是点一下也会有好反应。",
            PetMood.Curious => "好奇心很高，适合用小游戏、拖拽和隐藏反馈来逗它。",
            PetMood.Sleepy => "这时候更适合柔和一点的色调、节奏和打盹动画。",
            PetMood.Gloomy => "情绪低的时候，界面反馈最好轻柔一点，不要太吵。",
            _ => "现在更适合明显的提醒反馈，比如气泡、轻微抖动和恢复提示。"
        };
    }

    private static string GetEventCategoryLabel(EventCategory category)
    {
        return category switch
        {
            EventCategory.Story => "剧情",
            EventCategory.Routine => "日常",
            EventCategory.Reward => "奖励",
            EventCategory.Warning => "提醒",
            _ => "里程碑"
        };
    }

    private static string GetInventoryCategoryLabel(InventoryCategory category)
    {
        return category switch
        {
            InventoryCategory.Food => "食物",
            InventoryCategory.Toy => "玩具",
            InventoryCategory.Cleanser => "清洁品",
            InventoryCategory.Decor => "装饰",
            InventoryCategory.Medicine => "恢复品",
            _ => "兑换券"
        };
    }

    private static string GetEventAccent(EventCategory category)
    {
        return category switch
        {
            EventCategory.Story => "#F08A5D",
            EventCategory.Routine => "#2DAA9E",
            EventCategory.Reward => "#F6B94C",
            EventCategory.Warning => "#D95D5D",
            _ => "#A685FF"
        };
    }

    private static string PickNextTheme(string currentTheme)
    {
        return currentTheme switch
        {
            "日光小画室" => "纸灯小阁楼",
            "纸灯小阁楼" => "薄荷观星台",
            "薄荷观星台" => "烛光书房",
            _ => "日光小画室"
        };
    }

    private static string PickPetName(int index)
    {
        return index switch
        {
            0 => "柚子",
            1 => "麻薯",
            2 => "海苔",
            3 => "太妃",
            4 => "曲奇",
            _ => $"小团子{index + 1}"
        };
    }

    private static string GetMiniGameLabel(MiniGameType gameType)
    {
        return gameType switch
        {
            MiniGameType.SnackCatch => "接零食",
            MiniGameType.RhythmTap => "节奏点点",
            _ => "记忆翻翻"
        };
    }
}
