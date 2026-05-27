using System.Text.RegularExpressions;
using DesktopPet.Core.Enums;
using DesktopPet.Core.Models;

namespace DesktopPet.Application.Services;

internal static class PetGameLocalizationMigrator
{
    public static void Apply(PetUniverseState universe)
    {
        foreach (var slot in universe.Slots)
        {
            MigrateSlot(slot);
            MigratePet(slot.Companion);
        }
    }

    private static void MigrateSlot(PetSaveSlot slot)
    {
        slot.SlotName = slot.SlotName switch
        {
            "Sunrise Desk" => "晨光桌面",
            "Cozy Slot" => "温馨存档",
            _ => slot.SlotName
        };

        slot.CoverNote = slot.CoverNote switch
        {
            "The starter save focused on cozy routines." => "默认起始存档，适合先体验轻陪伴循环。",
            "A calm save built for long sessions." => "适合慢慢养成的一份轻松存档。",
            "A fresh local save with a new pet routine." => "一个全新的本地存档，适合从头慢慢养。",
            _ => slot.CoverNote
        };
    }

    private static void MigratePet(PetCompanion pet)
    {
        pet.Name = pet.Name switch
        {
            "Yuzu" => "柚子",
            "Mochi" => "麻薯",
            "Nori" => "海苔",
            "Taffy" => "太妃",
            "Biscuit" => "曲奇",
            _ => pet.Name
        };

        pet.SpeciesTitle = pet.SpeciesTitle switch
        {
            "Cinnamon Fox" => "肉桂小狐",
            _ => pet.SpeciesTitle
        };

        pet.CurrentTheme = pet.CurrentTheme switch
        {
            "Sunlit Atelier" => "日光小画室",
            "Paper Lantern Loft" => "纸灯小阁楼",
            "Mint Observatory" => "薄荷观星台",
            "Candle Library" => "烛光书房",
            _ => pet.CurrentTheme
        };

        pet.LastStoryBeat = pet.LastStoryBeat switch
        {
            "The new desktop nook smells like toast and warm paper." => "新的桌面小窝里有暖烘烘的纸张味和刚出炉的松软气息。",
            "It has already claimed the warmest corner of your desktop as its studio." => "它已经把你桌面上最温暖的那个角落，认认真真地占成了自己的小工作室。",
            _ => pet.LastStoryBeat
        };

        foreach (var item in pet.Inventory)
        {
            MigrateInventoryItem(item);
        }

        foreach (var task in pet.DailyTasks)
        {
            MigrateTask(task);
        }

        foreach (var entry in pet.EventLog)
        {
            MigrateEvent(entry);
        }
    }

    private static void MigrateInventoryItem(InventoryItemState item)
    {
        switch (item.ItemId)
        {
            case "berry-biscuit":
                item.Title = "莓果饼干";
                item.Description = "适合初期使用的柔软零食，能恢复饱腹。";
                break;
            case "foam-kit":
                item.Title = "泡泡清洁包";
                item.Description = "让宠物重新变香变整洁。";
                break;
            case "teddy-knot":
                item.Title = "毛绒结玩具";
                item.Description = "适合陪玩和营造小窝气氛的玩具。";
                break;
            case "health-tonic":
                item.Title = "健康补剂";
                item.Description = "在状态不好时使用的应急恢复品。";
                break;
            case "lantern-ticket":
                item.Title = "灯笼主题券";
                item.Description = "用于未来解锁更多房间主题和装饰风格。";
                break;
        }
    }

    private static void MigrateTask(TaskProgressState task)
    {
        switch (task.TaskId)
        {
            case "feed_twice":
                task.Title = "零食小日常";
                task.Description = "今天喂食两次。";
                break;
            case "clean_once":
                task.Title = "亮晶晶毛发";
                task.Description = "完成一次清洁。";
                break;
            case "play_once":
                task.Title = "今日街机签到";
                task.Description = "完成一次小游戏。";
                break;
            case "earn_coins":
                task.Title = "零钱叮当响";
                task.Description = "一天内累计赚到 40 金币。";
                break;
            case "cuddle_twice":
                task.Title = "亲密贴贴";
                task.Description = "摸摸抱抱两次。";
                break;
        }
    }

    private static void MigrateEvent(EventLogEntry entry)
    {
        entry.Title = entry.Title switch
        {
            "Moved in" => "搬进桌面",
            "Snack time" => "零食时间",
            "Mini-game clear" => "小游戏结算",
            "Shop purchase" => "商店购买",
            "New care day" => "新的一天",
            "Cleanup done" => "清洁完成",
            "Power nap" => "小睡片刻",
            "Cuddle loop" => "贴贴成功",
            "Nook upgrade" => "小窝升级",
            "Recovery item used" => "使用恢复道具",
            "Daily payout" => "每日奖励到账",
            "Arcade mood" => "想玩游戏",
            "Idle desktop wander" => "桌面闲逛",
            "Name changed" => "名字更新",
            _ => entry.Title
        };

        entry.Description = entry.Description switch
        {
            "The pet has claimed a new desktop corner and is eager to settle in." => "它正式把你的桌面角落当成了自己的新小窝。",
            "It hugged the biscuit with both paws and ate every crumb with serious focus." => "它把饼干抱在怀里认真啃完，连尾巴都跟着轻轻晃了起来。",
            "Fresh bubbles later, the pet looks fluffier and far more willing to show off." => "洗香香之后整只都蓬松了，连精神都明显亮起来了。",
            "It tucked itself into a tiny nap and woke up with a sharper sparkle in its eyes." => "它抱着软垫打了个盹，醒来时连眼神都更有神采了。",
            "The pet melted into the cuddle, then happily nudged your cursor for more." => "它整只靠了过来蹭了蹭你，看起来已经完全放松下来了。",
            "A mini-game session is ready from the dashboard panel." => "小游戏入口已经准备好，可以直接开始。",
            "Daily login rewards were added to the local save." => "新的每日奖励已经加入本地存档。",
            "The pet paced around your icons and left a tiny trail of curiosity behind." => "它在你的图标之间转了好几圈，看起来对整个桌面都充满兴趣。",
            _ => MigrateDynamicEventDescription(entry.Description)
        };
    }

    private static string MigrateDynamicEventDescription(string description)
    {
        if (description.Contains("finished with", StringComparison.OrdinalIgnoreCase) &&
            description.Contains("points", StringComparison.OrdinalIgnoreCase) &&
            description.Contains("coins", StringComparison.OrdinalIgnoreCase))
        {
            var match = Regex.Match(description, @"^(?<game>.+?) finished with (?<score>\d+) points\. You earned (?<coins>\d+) coins\.$");
            if (match.Success)
            {
                var game = match.Groups["game"].Value switch
                {
                    "Snack Catch" => "接零食",
                    "Rhythm Tap" => "节奏点点",
                    "Memory Flip" => "记忆翻翻",
                    _ => "小游戏"
                };

                return $"{game}结束，得分 {match.Groups["score"].Value}，获得 {match.Groups["coins"].Value} 金币。";
            }
        }

        if (description.StartsWith("Purchased ", StringComparison.OrdinalIgnoreCase))
        {
            return "已完成一次商店购买。";
        }

        if (description.Contains("now knows the pet as", StringComparison.OrdinalIgnoreCase))
        {
            return "当前存档里的宠物名字已经更新。";
        }

        return description;
    }
}
