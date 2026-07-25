using System.Collections.Generic;
using System.Linq;

namespace MouseMasterConfigurator
{
    internal static class BindingCatalog
    {
        public static readonly IList<CategoryDefinition> Categories = new List<CategoryDefinition>
        {
            new CategoryDefinition("general", "基础", "激活、退出与全局行为"),
            new CategoryDefinition("movement", "移动", "方向、速度与边缘定位"),
            new CategoryDefinition("mouse", "鼠标与滚轮", "点击、拖拽和四向滚动"),
            new CategoryDefinition("modes", "定位模式", "网格、窗口、Hint 与多屏操作"),
            new CategoryDefinition("hints", "Hint 键盘", "标签选择键与撤销键"),
            new CategoryDefinition("automation", "重映射", "前进后退、方向键和 Alt-Tab")
        };

        public static readonly IList<NumericSettingDefinition> NumericSettings =
            new List<NumericSettingDefinition>
            {
                new NumericSettingDefinition(
                    "mouse-max-velocity",
                    "movement",
                    "鼠标最高速度",
                    "调整普通档连续移动的速度上限；慢速、快速和超慢速分支保持不变。",
                    "px/s",
                    1,
                    100000,
                    100),
                new NumericSettingDefinition(
                    "mouse-acceleration",
                    "movement",
                    "鼠标加速度",
                    "调整普通档达到最高速度的快慢；设为 0 可关闭加速。",
                    "px/s²",
                    0,
                    100000,
                    100),
                new NumericSettingDefinition(
                    "wheel-max-velocity",
                    "mouse",
                    "滚轮最高速度",
                    "调整普通档连续滚动的速度上限；速度修饰键分支保持不变。",
                    "px/s",
                    1,
                    100000,
                    100),
                new NumericSettingDefinition(
                    "wheel-acceleration",
                    "mouse",
                    "滚轮加速度",
                    "调整普通档达到滚轮最高速度的快慢；设为 0 可关闭加速。",
                    "px/s²",
                    0,
                    100000,
                    100)
            };

        public static readonly IList<ActionDefinition> Actions = new List<ActionDefinition>
        {
            new ActionDefinition(
                "activate", "general", "激活 / 切换普通模式",
                "从空闲模式进入键盘鼠标模式；在普通模式中再次按下则退出。",
                "leftalt+e|leftalt+capslock", null, true, true, false, "idle"),
            new ActionDefinition(
                "exit", "general", "退出到空闲模式",
                "在普通、网格、二级 Hint 和屏幕选择模式中立即退出。",
                "q|p", "exit", true, true, true, "normal", "grid", "hint2", "screen"),
            new ActionDefinition(
                "clickdisable", "general", "左键单击后退出",
                "按下时按住左键，松开时完成单击并返回空闲模式。",
                ".", "clickthendisable", false, false, true, "normal"),
            new ActionDefinition(
                "passthroughexit", "general", "退出并保留原快捷键",
                "退出普通模式，同时允许当前应用继续收到这些快捷键。",
                "leftctrl+f|leftctrl+l|leftctrl+e|f2|f3|/", null, true, true, true, "normal"),

            new ActionDefinition(
                "moveup", "movement", "向上移动",
                "普通模式连续移动；也用于边缘、网格和窗口定位。",
                "i", "up", false, false, true, "normal", "edge", "grid", "window"),
            new ActionDefinition(
                "movedown", "movement", "向下移动",
                "普通模式连续移动；也用于边缘、网格和窗口定位。",
                "k", "down", false, false, true, "normal", "edge", "grid", "window"),
            new ActionDefinition(
                "moveleft", "movement", "向左移动",
                "普通模式连续移动；也用于边缘、网格和窗口定位。",
                "j", "left", false, false, true, "normal", "edge", "grid", "window"),
            new ActionDefinition(
                "moveright", "movement", "向右移动",
                "普通模式连续移动；也用于边缘、网格和窗口定位。",
                "l", "right", false, false, true, "normal", "edge", "grid", "window"),
            new ActionDefinition(
                "fast", "movement", "快速移动",
                "按住后提高鼠标和滚轮的最高速度与加速度。",
                "v|b", "fast", false, true, true, "normal", "edge"),
            new ActionDefinition(
                "slow", "movement", "慢速移动",
                "按住后降低鼠标和滚轮最高速度。",
                "leftshift", "slow", false, true, true, "normal-speed"),
            new ActionDefinition(
                "superslow", "movement", "超慢速移动",
                "按住后进入精细定位速度。",
                "capslock", "superslow", false, true, true, "normal-speed"),
            new ActionDefinition(
                "edge", "movement", "屏幕边缘模式",
                "按住并配合方向键，跳到当前屏幕有效区域边缘。",
                "rightalt", "edge", false, false, true, "normal"),

            new ActionDefinition(
                "leftbutton", "mouse", "鼠标左键",
                "支持按住和拖拽；不带修饰键时仍兼容 Ctrl+单击。",
                ";", "leftbutton", true, true, true, "normal", "edge"),
            new ActionDefinition(
                "middlebutton", "mouse", "鼠标中键",
                "按下和释放对应鼠标中键。",
                "rightshift", "middlebutton", true, true, true, "normal", "edge"),
            new ActionDefinition(
                "rightbutton", "mouse", "鼠标右键",
                "支持按住和拖拽；不带修饰键时仍兼容 Ctrl+单击。",
                "'", "rightbutton", true, true, true, "normal", "edge"),
            new ActionDefinition(
                "toggleleft", "mouse", "锁定 / 释放鼠标左键",
                "适合不持续按键的长距离拖拽。",
                "n", "toggleleft", true, true, true, "normal", "edge"),
            new ActionDefinition(
                "wheelup", "mouse", "向上滚动",
                "按住开始滚动，松开停止；支持组合键和备用键。",
                ",", "wheelup", true, true, true, "normal"),
            new ActionDefinition(
                "wheeldown", "mouse", "向下滚动",
                "按住开始滚动，松开停止；支持组合键和备用键。",
                "m", "wheeldown", true, true, true, "normal"),
            new ActionDefinition(
                "wheelleft", "mouse", "向左滚动",
                "可以设置为 Shift + U 等组合键。",
                "u", "wheelleft", true, true, true, "normal"),
            new ActionDefinition(
                "wheelright", "mouse", "向右滚动",
                "可以设置为 Shift + O 等组合键。",
                "o", "wheelright", true, true, true, "normal"),

            new ActionDefinition(
                "gridmode", "modes", "屏幕网格模式",
                "进入网格；在网格中再次使用该键可返回普通模式。",
                "g", "grid", true, true, true, "normal", "grid"),
            new ActionDefinition(
                "windowmode", "modes", "活动窗口定位模式",
                "按住组合中的修饰键进入；主键在窗口模式中用于跳到中心。",
                "leftshift+g", null, true, false, true, "normal", "window"),
            new ActionDefinition(
                "hintmode", "modes", "屏幕 Hint",
                "在活动屏幕显示位置标签。",
                "f", "hint", true, true, true, "normal"),
            new ActionDefinition(
                "uihintmode", "modes", "UI Hint",
                "标记活动窗口中由 Windows UI Automation 暴露的控件。",
                "leftalt+f", null, true, false, true, "normal"),
            new ActionDefinition(
                "hint2modifier", "modes", "二级 Hint 修饰键",
                "一级 Hint 选择完成时按住它，进入局部放大的二级 Hint。",
                "leftshift", "hint2mod", false, false, true, "hint1"),
            new ActionDefinition(
                "screenselection", "modes", "屏幕选择",
                "为每块显示器显示一个标签并移动鼠标。",
                "c", "screenselection", true, true, true, "normal", "screen"),
            new ActionDefinition(
                "cancel", "modes", "取消 / 返回",
                "用于退出网格、Hint、屏幕选择和 UI Hint。",
                "esc", null, false, true, true, "grid", "hint1", "hint2", "screen", "ui"),
            new ActionDefinition(
                "hintback", "modes", "Hint 撤销 / 返回",
                "撤销标签输入、返回上一级 Hint，或退出屏幕选择。",
                "backspace", null, false, true, true, "hint1", "hint2", "screen", "ui"),

            new ActionDefinition(
                "hint1keys", "hints", "一级 / UI Hint 选择键",
                "常规分辨率下生成一级屏幕 Hint，并用于 UI Hint。",
                "q|w|e|r|t|a|s|d|f|g|z|x|c|v|b|y|u|i|o|p|h|j|k|l|;|n|m|,|.|/",
                "hint1key", false, true, true, "hint1-default", "ui"),
            new ActionDefinition(
                "hint2keys", "hints", "二级 Hint 选择键",
                "常规分辨率下生成二级精确定位标签。",
                "q|w|e|r|u|i|o|p|a|s|d|f|j|k|l|;|z|x|c|v|m|,|.|/",
                "hint2key", false, true, true, "hint2-default"),
            new ActionDefinition(
                "extendedhint1keys", "hints", "一级 Hint 扩展选择键",
                "4K、QHD 和超宽屏覆盖配置使用的 40 键集合。",
                "1|2|3|4|5|6|7|8|9|0|q|w|e|r|t|y|u|i|o|p|a|s|d|f|g|h|j|k|l|;|z|x|c|v|b|n|m|,|.|/",
                "extendedhint1key", false, true, true, "hint1-extended"),
            new ActionDefinition(
                "extendedhint2keys", "hints", "二级 Hint 扩展选择键",
                "高分辨率二级 Hint 使用的 40 键集合。",
                "1|2|3|4|5|6|7|8|9|0|q|w|e|r|t|y|u|i|o|p|a|s|d|f|g|h|j|k|l|;|z|x|c|v|b|n|m|,|.|/",
                "extendedhint2key", false, true, true, "hint2-extended"),
            new ActionDefinition(
                "screenhintkeys", "hints", "显示器标签选择键",
                "按显示器顺序分配标签；最多提供九个快捷键。",
                "j|k|l|;|a|s|d|f|g", "hintscreenselectionkey", false, true, true, "screen"),

            new ActionDefinition(
                "navigateback", "automation", "应用后退",
                "普通模式中向当前应用发送 Alt + Left Arrow；专注模式会停用输出。",
                "h", "navigateback", true, true, true, "normal"),
            new ActionDefinition(
                "navigateforward", "automation", "应用前进",
                "普通模式中向当前应用发送 Alt + Right Arrow；专注模式会停用输出。",
                "y", "navigateforward", true, true, true, "normal"),
            new ActionDefinition(
                "arrowmodifier", "automation", "方向键映射修饰键",
                "按住后，当前移动方向键会输出系统方向键；专注模式中停用。",
                "leftalt", "arrowmod", false, false, true, "normal-arrow"),
            new ActionDefinition(
                "alttab", "automation", "Alt-Tab 后自动居中",
                "窗口切换结束后将鼠标移动到新活动窗口中心。",
                "leftalt+tab", null, true, false, true, "idle", "normal")
        };

        public static ActionDefinition FindAction(string id)
        {
            return Actions.First(delegate(ActionDefinition action) { return action.Id == id; });
        }

        public static CategoryDefinition FindCategory(string id)
        {
            return Categories.First(delegate(CategoryDefinition category) { return category.Id == id; });
        }
    }
}
