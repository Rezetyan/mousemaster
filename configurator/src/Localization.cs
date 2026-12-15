using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Win32;

namespace MouseMasterConfigurator
{
    internal enum UiLanguage
    {
        Chinese,
        English,
        Vietnamese
    }

    /// <summary>
    /// Provides every user-visible string in Chinese, English and Vietnamese. The active
    /// language defaults to the OS UI culture and can be overridden by the user;
    /// the override is persisted under HKCU\Software\MouseMasterConfigurator.
    /// Catalog definitions (categories, actions, numeric settings) resolve their
    /// Title/Description through this class at access time, so switching the
    /// language re-renders the whole UI without a restart.
    /// </summary>
    internal static class L10n
    {
        private const string RegistryKeyPath = @"Software\MouseMasterConfigurator";
        private const string RegistryValueName = "Language";

        private static UiLanguage language = DetectDefaultLanguage();

        public static UiLanguage Language
        {
            get { return language; }
            set { language = value; }
        }

        /// <summary>
        /// Self-tests disable persistence so clicking the language switcher from a
        /// headless test never touches the user's registry.
        /// </summary>
        public static bool PersistenceEnabled { get; set; }

        static L10n()
        {
            PersistenceEnabled = true;
        }

        public static string T(string key)
        {
            string value;
            if (CatalogFor(language).TryGetValue(key, out value))
                return value;
            // English is the complete reference catalog; every other language falls back to it.
            if (English.TryGetValue(key, out value))
                return value;
            if (Chinese.TryGetValue(key, out value))
                return value;
            return key;
        }

        /// <summary>Keys present in the English reference catalog but absent from the given one.</summary>
        public static List<string> MissingKeys(UiLanguage target)
        {
            var missing = new List<string>();
            Dictionary<string, string> catalog = CatalogFor(target);
            foreach (string key in English.Keys)
            {
                if (!catalog.ContainsKey(key))
                    missing.Add(key);
            }
            return missing;
        }

        public static string F(string key, object arg0)
        {
            return string.Format(CultureInfo.InvariantCulture, T(key), arg0);
        }

        public static string F(string key, object arg0, object arg1)
        {
            return string.Format(CultureInfo.InvariantCulture, T(key), arg0, arg1);
        }

        public static string F(string key, params object[] args)
        {
            return string.Format(CultureInfo.InvariantCulture, T(key), args);
        }

        /// <summary>Reads the persisted language; falls back to the OS UI culture.</summary>
        public static UiLanguage LoadPreference()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath, false))
                {
                    if (key != null)
                    {
                        string value = key.GetValue(RegistryValueName) as string;
                        if (string.Equals(value, "en-US", StringComparison.OrdinalIgnoreCase))
                            return UiLanguage.English;
                        if (string.Equals(value, "zh-CN", StringComparison.OrdinalIgnoreCase))
                            return UiLanguage.Chinese;
                        if (string.Equals(value, "vi-VN", StringComparison.OrdinalIgnoreCase))
                            return UiLanguage.Vietnamese;
                    }
                }
            }
            catch
            {
            }
            return DetectDefaultLanguage();
        }

        public static void SavePreference()
        {
            if (!PersistenceEnabled)
                return;
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RegistryKeyPath))
                {
                    if (key != null)
                    {
                        key.SetValue(RegistryValueName, CultureName(language));
                    }
                }
            }
            catch
            {
            }
        }

        private static string CultureName(UiLanguage value)
        {
            switch (value)
            {
                case UiLanguage.Chinese:
                    return "zh-CN";
                case UiLanguage.Vietnamese:
                    return "vi-VN";
                default:
                    return "en-US";
            }
        }

        private static UiLanguage DetectDefaultLanguage()
        {
            string name = CultureInfo.CurrentUICulture.Name;
            if (name.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
                return UiLanguage.Chinese;
            if (name.StartsWith("vi", StringComparison.OrdinalIgnoreCase))
                return UiLanguage.Vietnamese;
            return UiLanguage.English;
        }

        // A method rather than a static field: static initializers run in textual
        // order and the catalogs below are declared after this point.
        private static Dictionary<string, string> CatalogFor(UiLanguage value)
        {
            switch (value)
            {
                case UiLanguage.Chinese:
                    return Chinese;
                case UiLanguage.Vietnamese:
                    return Vietnamese;
                default:
                    return English;
            }
        }

        private static readonly Dictionary<string, string> Chinese =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "app.title", "MouseMaster 个性化配置" },
                { "sidebar.subtitle", "个性化配置" },
                { "sidebar.file", "当前配置文件" },
                { "search.cue", "搜索操作或说明" },

                { "focus.title", "专注模式" },
                { "focus.on", "已启用：普通及子模式会吸收全部键盘事件" },
                { "focus.off", "激活后吞掉全部键盘事件，并停用对外键盘宏" },

                { "category.general.title", "基础" },
                { "category.general.description", "激活、退出与全局行为" },
                { "category.movement.title", "移动" },
                { "category.movement.description", "方向、速度与边缘定位" },
                { "category.mouse.title", "鼠标与滚轮" },
                { "category.mouse.description", "点击、拖拽和四向滚动" },
                { "category.modes.title", "定位模式" },
                { "category.modes.description", "网格、窗口、Hint 与多屏操作" },
                { "category.hints.title", "Hint 键盘" },
                { "category.hints.description", "标签选择键与撤销键" },
                { "category.automation.title", "重映射" },
                { "category.automation.description", "前进后退、方向键和 Alt-Tab" },
                { "category.advanced.title", "v91 高级设置" },
                { "category.advanced.description", "递归 Hint、Decoration、UI Hint、Zoom 与变量表达式" },

                { "num.mouse-max-velocity.title", "鼠标最高速度" },
                { "num.mouse-max-velocity.description", "调整普通档连续移动的速度上限；慢速、快速和超慢速分支保持不变。" },
                { "num.mouse-acceleration.title", "鼠标加速度" },
                { "num.mouse-acceleration.description", "调整普通档达到最高速度的快慢；设为 0 可关闭加速。" },
                { "num.wheel-max-velocity.title", "滚轮最高速度" },
                { "num.wheel-max-velocity.description", "调整普通档连续滚动的速度上限；速度修饰键分支保持不变。" },
                { "num.wheel-acceleration.title", "滚轮加速度" },
                { "num.wheel-acceleration.description", "调整普通档达到滚轮最高速度的快慢；设为 0 可关闭加速。" },

                { "action.activate.title", "激活 / 切换普通模式" },
                { "action.activate.description", "从空闲模式进入键盘鼠标模式；在普通模式中再次按下则退出。" },
                { "action.exit.title", "退出到空闲模式" },
                { "action.exit.description", "在普通、网格、二级 Hint 和屏幕选择模式中立即退出。" },
                { "action.clickdisable.title", "左键单击后退出" },
                { "action.clickdisable.description", "按下时按住左键，松开时完成单击并返回空闲模式。" },
                { "action.passthroughexit.title", "退出并保留原快捷键" },
                { "action.passthroughexit.description", "退出普通模式，同时允许当前应用继续收到这些快捷键。" },
                { "action.moveup.title", "向上移动" },
                { "action.moveup.description", "普通模式连续移动；也用于边缘、网格和窗口定位。" },
                { "action.movedown.title", "向下移动" },
                { "action.movedown.description", "普通模式连续移动；也用于边缘、网格和窗口定位。" },
                { "action.moveleft.title", "向左移动" },
                { "action.moveleft.description", "普通模式连续移动；也用于边缘、网格和窗口定位。" },
                { "action.moveright.title", "向右移动" },
                { "action.moveright.description", "普通模式连续移动；也用于边缘、网格和窗口定位。" },
                { "action.fast.title", "快速移动" },
                { "action.fast.description", "按住后提高鼠标和滚轮的最高速度与加速度。" },
                { "action.slow.title", "慢速移动" },
                { "action.slow.description", "按住后降低鼠标和滚轮最高速度。" },
                { "action.superslow.title", "超慢速移动" },
                { "action.superslow.description", "按住后进入精细定位速度。" },
                { "action.edge.title", "屏幕边缘模式" },
                { "action.edge.description", "按住并配合方向键，跳到当前屏幕有效区域边缘。" },
                { "action.leftbutton.title", "鼠标左键" },
                { "action.leftbutton.description", "支持按住和拖拽；不带修饰键时仍兼容 Ctrl+单击。" },
                { "action.middlebutton.title", "鼠标中键" },
                { "action.middlebutton.description", "按下和释放对应鼠标中键。" },
                { "action.rightbutton.title", "鼠标右键" },
                { "action.rightbutton.description", "支持按住和拖拽；不带修饰键时仍兼容 Ctrl+单击。" },
                { "action.toggleleft.title", "锁定 / 释放鼠标左键" },
                { "action.toggleleft.description", "适合不持续按键的长距离拖拽。" },
                { "action.wheelup.title", "向上滚动" },
                { "action.wheelup.description", "按住开始滚动，松开停止；支持组合键和备用键。" },
                { "action.wheeldown.title", "向下滚动" },
                { "action.wheeldown.description", "按住开始滚动，松开停止；支持组合键和备用键。" },
                { "action.wheelleft.title", "向左滚动" },
                { "action.wheelleft.description", "可以设置为 Shift + U 等组合键。" },
                { "action.wheelright.title", "向右滚动" },
                { "action.wheelright.description", "可以设置为 Shift + O 等组合键。" },
                { "action.gridmode.title", "屏幕网格模式" },
                { "action.gridmode.description", "进入网格；在网格中再次使用该键可返回普通模式。" },
                { "action.windowmode.title", "活动窗口定位模式" },
                { "action.windowmode.description", "按住组合中的修饰键进入；主键在窗口模式中用于跳到中心。" },
                { "action.hintmode.title", "屏幕 Hint" },
                { "action.hintmode.description", "在活动屏幕显示位置标签。" },
                { "action.uihintmode.title", "UI Hint" },
                { "action.uihintmode.description", "标记活动窗口中由 Windows UI Automation 暴露的控件。" },
                { "action.hint2modifier.title", "二级 Hint 修饰键" },
                { "action.hint2modifier.description", "一级 Hint 选择完成时按住它，进入局部放大的二级 Hint。" },
                { "action.screenselection.title", "屏幕选择" },
                { "action.screenselection.description", "为每块显示器显示一个标签并移动鼠标。" },
                { "action.cancel.title", "取消 / 返回" },
                { "action.cancel.description", "用于退出网格、Hint、屏幕选择和 UI Hint。" },
                { "action.hintback.title", "Hint 撤销 / 返回" },
                { "action.hintback.description", "撤销标签输入、返回上一级 Hint，或退出屏幕选择。" },
                { "action.hint1keys.title", "一级 / UI Hint 选择键" },
                { "action.hint1keys.description", "常规分辨率下生成一级屏幕 Hint，并用于 UI Hint。" },
                { "action.hint2keys.title", "二级 Hint 选择键" },
                { "action.hint2keys.description", "常规分辨率下生成二级精确定位标签。" },
                { "action.extendedhint1keys.title", "一级 Hint 扩展选择键" },
                { "action.extendedhint1keys.description", "4K、QHD 和超宽屏覆盖配置使用的 40 键集合。" },
                { "action.extendedhint2keys.title", "二级 Hint 扩展选择键" },
                { "action.extendedhint2keys.description", "高分辨率二级 Hint 使用的 40 键集合。" },
                { "action.screenhintkeys.title", "显示器标签选择键" },
                { "action.screenhintkeys.description", "按显示器顺序分配标签；最多提供九个快捷键。" },
                { "action.navigateback.title", "应用后退" },
                { "action.navigateback.description", "普通模式中向当前应用发送 Alt + Left Arrow；专注模式会停用输出。" },
                { "action.navigateforward.title", "应用前进" },
                { "action.navigateforward.description", "普通模式中向当前应用发送 Alt + Right Arrow；专注模式会停用输出。" },
                { "action.arrowmodifier.title", "方向键映射修饰键" },
                { "action.arrowmodifier.description", "按住后，当前移动方向键会输出系统方向键；专注模式中停用。" },
                { "action.alttab.title", "Alt-Tab 后自动居中" },
                { "action.alttab.description", "窗口切换结束后将鼠标移动到新活动窗口中心。" },

                { "advanced.mode", "编辑模式 / 属性范围" },
                { "advanced.section", "MouseMaster v91 属性" },
                { "advanced.search", "高级属性搜索结果" },
                { "advanced.unset", "未设置（继承或使用默认值）" },
                { "advanced.raw.description", "原始 v91 属性；未修改时会保留原文、注释和连续行。" },
                { "advanced.add.key", "完整属性键，例如 hint1-mode.hint.grid-area" },
                { "advanced.add.value", "属性值或多行表达式" },
                { "advanced.add.button", "添加属性" },
                { "advanced.property.hint-grid-area.title", "Hint 区域来源" },
                { "advanced.property.hint-grid-area.description", "选择递归 Hint 或普通 Hint 扫描和布局使用的区域。" },
                { "advanced.property.hint-grid-area-center.title", "Hint 区域中心" },
                { "advanced.property.hint-grid-area-center.description", "设置 Hint 区域的中心点；复杂条件可在原始编辑框中保留。" },
                { "advanced.property.hint-grid-area-width.title", "Hint 区域宽度比例" },
                { "advanced.property.hint-grid-area-width.description", "按区域来源缩放 Hint 区域宽度，范围为大于 0 的比例。" },
                { "advanced.property.hint-grid-area-height.title", "Hint 区域高度比例" },
                { "advanced.property.hint-grid-area-height.description", "按区域来源缩放 Hint 区域高度，范围为大于 0 的比例。" },
                { "advanced.property.hint-grid-cell-sizing.title", "Hint 单元格尺寸" },
                { "advanced.property.hint-grid-cell-sizing.description", "使用固定像素单元格，或让递归 Hint 根据网格适配单元格。" },
                { "advanced.property.hint-grid-max-rows.title", "Hint 最大行数" },
                { "advanced.property.hint-grid-max-rows.description", "递归 Hint 网格允许的最大行数。" },
                { "advanced.property.hint-grid-max-columns.title", "Hint 最大列数" },
                { "advanced.property.hint-grid-max-columns.description", "递归 Hint 网格允许的最大列数。" },
                { "advanced.property.hint-label-override.title", "Hint 标签覆盖" },
                { "advanced.property.hint-label-override.description", "使用自定义键列表作为标签，不改变实际选择键。" },
                { "advanced.property.hint-vertical-alignment.title", "Hint 字体垂直对齐" },
                { "advanced.property.hint-vertical-alignment.description", "设置 Hint 标签在单元格中的垂直对齐方式。" },
                { "advanced.property.zoom-area-source.title", "Zoom 区域来源" },
                { "advanced.property.zoom-area-source.description", "选择按比例取景，或使用最后选中的 Hint 单元格。" },
                { "advanced.property.zoom-area-width.title", "Zoom 区域宽度比例" },
                { "advanced.property.zoom-area-width.description", "按区域来源缩放 Zoom 区域宽度。" },
                { "advanced.property.zoom-area-height.title", "Zoom 区域高度比例" },
                { "advanced.property.zoom-area-height.description", "按区域来源缩放 Zoom 区域高度。" },
                { "advanced.property.zoom-center.title", "Zoom 中心" },
                { "advanced.property.zoom-center.description", "设置 Zoom 取景中心。" },
                { "advanced.property.zoom-percent.title", "Zoom 倍率" },
                { "advanced.property.zoom-percent.description", "设置放大倍率；复杂条件表达式会使用原始编辑框。" },
                { "advanced.property.zoom-animation-enabled.title", "启用 Zoom 动画" },
                { "advanced.property.zoom-animation-enabled.description", "启用或关闭 Zoom 过渡动画。" },
                { "advanced.property.zoom-animation-easing.title", "Zoom 动画缓动" },
                { "advanced.property.zoom-animation-easing.description", "设置 Zoom 动画曲线；可填写名称或数值指数。" },
                { "advanced.property.zoom-animation-duration.title", "Zoom 动画时长" },
                { "advanced.property.zoom-animation-duration.description", "设置 Zoom 动画时长（毫秒）。" },
                { "advanced.property.indicator-render-as-cursor.title", "Indicator 作为系统光标" },
                { "advanced.property.indicator-render-as-cursor.description", "让 Indicator 使用系统光标渲染。" },
                { "advanced.property.indicator-enabled.title", "启用 Indicator" },
                { "advanced.property.indicator-enabled.description", "启用或关闭当前模式的 Indicator。" },

                { "search.title", "搜索结果" },
                { "search.description", "匹配“{0}”的操作" },
                { "section.count.one", "{0} 项设置" },
                { "section.count.many", "{0} 项设置" },
                { "alttab.title", "启用 Alt-Tab 自动居中" },
                { "alttab.description", "关闭后保留其他重映射，但不再监听窗口切换。" },
                { "row.empty", "没有找到匹配的操作。" },

                { "binding.none", "点击设置快捷键" },
                { "binding.more", "  ·  共 {0} 项" },
                { "binding.clearTip", "清除该操作的全部快捷键" },

                { "button.restore", "恢复默认" },
                { "button.reload", "重新读取" },
                { "button.save", "保存并应用" },
                { "button.preset", "预设方案" },
                { "preset.ijkl", "IJKL 方案（推荐）" },
                { "preset.wasd", "WASD 方案" },
                { "msg.preset", "切换预设方案" },
                { "msg.preset.body", "mousemaster.properties 将立即替换为预设“{0}”，未保存的 GUI 修改会丢失。\n\n当前文件会先保存为 mousemaster.properties.gui-backup。" },
                { "msg.presetFail", "切换预设方案失败" },
                { "status.presetApplied", "已切换到预设“{0}”；之前的配置在 .gui-backup 文件中。" },
                { "status.presetFail", "切换预设方案失败：{0}" },

                { "status.loading", "正在读取配置…" },
                { "status.ready", "已连接配置文件，所有修改会在保存后热加载。" },
                { "status.reloaded", "已重新读取配置文件。" },
                { "status.loadFail", "无法读取配置文件：{0}" },
                { "status.dirty", "有尚未保存的修改。" },
                { "status.updated", "已更新“{0}”，尚未保存。" },
                { "status.saved", "已保存并应用；MouseMaster 会自动重新加载配置。" },
                { "status.saveFail", "保存失败：{0}" },
                { "status.restored", "已恢复默认设置；原配置保存在 .gui-backup 文件中。" },
                { "status.restoreFail", "恢复失败：{0}" },
                { "status.conflict", "存在冲突，旧操作中的冲突按键已清除。" },

                { "conflict.message", "已保留“{0}”的新设置，并清除冲突：{1}" },
                { "conflict.detail", "“{0}”中的 {1}" },
                { "conflict.joinChords", "、" },
                { "conflict.joinDetails", "；" },

                { "msg.noSet", "无法设置快捷键" },
                { "msg.conflict", "按键冲突已自动处理" },
                { "msg.readFail", "读取配置失败" },
                { "msg.external", "检测到外部修改" },
                { "msg.external.body", "配置文件在本程序之外发生了变化。是否把当前 GUI 设置合并到最新文件？" },
                { "msg.saveFail", "保存配置失败" },
                { "msg.discard", "放弃未保存修改" },
                { "msg.discard.body", "重新读取会丢弃尚未保存的 GUI 修改。是否继续？" },
                { "msg.restore", "恢复默认设置" },
                { "msg.restore.body", "将立即把 mousemaster.properties 恢复为配置器内置的原始默认版本。\n\n当前文件会先保存为 mousemaster.properties.gui-backup。" },
                { "msg.restoreFail", "恢复默认失败" },
                { "msg.unsaved", "未保存修改" },
                { "msg.unsaved.body", "还有尚未保存的修改。确定关闭吗？" },

                { "error.fatal", "MouseMaster 配置器错误" },
                { "error.unknown", "发生未知错误。" },
                { "error.noConfig", "找不到 mousemaster.properties。" },

                { "dialog.title", "设置快捷键" },
                { "dialog.capture", "点击后按下快捷键" },
                { "dialog.capturing", "请按下快捷键…" },
                { "dialog.hintModifiers", "支持 Ctrl、Shift、Alt、Win 组合；单独松开修饰键可绑定修饰键本身。" },
                { "dialog.hintSingle", "此操作仅支持单键。" },
                { "dialog.hintListening", "正在监听键盘。Esc、Tab、Enter 也可以直接作为快捷键。" },
                { "dialog.hintReserved", "F24 由配置器保留用于表示已清空的绑定，请选择其他按键。" },
                { "dialog.hintRejectCombo", "此操作仅支持单键，请松开修饰键后重试。" },
                { "dialog.captureMore", "继续添加快捷键" },
                { "dialog.captureRedo", "重新设置快捷键" },
                { "dialog.hintMore", "可以继续添加备用键；保存后会自动处理冲突。" },
                { "dialog.hintDone", "保存后会自动检查并处理冲突。" },
                { "dialog.remove", "删除选中项" },
                { "dialog.clear", "全部清除" },
                { "dialog.cancel", "取消" },
                { "dialog.save", "使用这些快捷键" },
                { "dialog.modifierPending", "{0}（松开以使用）" },

                { "engine.activateRequired", "至少需要保留一个激活快捷键。" },
                { "engine.windowModifier", "活动窗口定位模式必须包含至少一个修饰键。" },
                { "engine.altTabModifier", "Alt-Tab 自动居中需要一个包含修饰键的快捷键。" },
                { "engine.range", "{0}必须在 {1} 到 {2} 之间。" },
                { "engine.singleOnly", "{0} 仅支持单键，不支持组合修饰键。" },
                { "engine.required", "{0} 是必需操作，不能清空。" },
                { "engine.choice", "{0} 必须是以下值之一：{1}。" },
                { "engine.boolean", "{0} 必须是 true 或 false。" },
                { "engine.color", "{0} 必须是 #RRGGBB 或 #RRGGBBAA 颜色。" },
                { "engine.variableName", "变量名“{0}”无效、重复保留或与按键冲突。" },
                { "engine.virtualKey", "虚拟键名“{0}”无效。" },
                { "engine.uiHintArea", "UI Hint 不能设置区域宽度、高度或中心属性。" },
                { "engine.uiHintSource", "UI Hint 的区域来源不能是 last-selected-hint-cell。" },
                { "engine.advancedRequired", "属性键和值都不能为空。" },
                { "engine.advancedKey", "只允许添加 v91 Hint、Zoom、Indicator、Decoration、变量或虚拟键属性。" },
                { "engine.advancedDuplicate", "该高级属性已经存在，请直接编辑现有行。" },
                { "msg.advanced", "高级属性编辑失败" }
            };

        private static readonly Dictionary<string, string> English =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "app.title", "MouseMaster Configurator" },
                { "sidebar.subtitle", "Configurator" },
                { "sidebar.file", "Current configuration file" },
                { "search.cue", "Search actions or descriptions" },

                { "focus.title", "Focus Mode" },
                { "focus.on", "Enabled: normal and sub-modes absorb all keyboard events" },
                { "focus.off", "While active, swallows all keyboard events and disables outbound macros" },

                { "category.general.title", "General" },
                { "category.general.description", "Activation, exit and global behavior" },
                { "category.movement.title", "Movement" },
                { "category.movement.description", "Direction, speed and edge positioning" },
                { "category.mouse.title", "Mouse & Wheel" },
                { "category.mouse.description", "Clicks, drags and four-way scrolling" },
                { "category.modes.title", "Position Modes" },
                { "category.modes.description", "Grid, window, hint and multi-screen modes" },
                { "category.hints.title", "Hint Keys" },
                { "category.hints.description", "Label selection and undo keys" },
                { "category.automation.title", "Remapping" },
                { "category.automation.description", "Back/forward, arrow keys and Alt-Tab" },
                { "category.advanced.title", "v91 Advanced" },
                { "category.advanced.description", "Recursive hints, decorations, UI hint scope, zoom and variables" },

                { "num.mouse-max-velocity.title", "Mouse Max Speed" },
                { "num.mouse-max-velocity.description", "Normal-tier continuous-move speed limit; slow, fast and super-slow branches are unchanged." },
                { "num.mouse-acceleration.title", "Mouse Acceleration" },
                { "num.mouse-acceleration.description", "How fast the normal tier reaches max speed; set to 0 to disable acceleration." },
                { "num.wheel-max-velocity.title", "Wheel Max Speed" },
                { "num.wheel-max-velocity.description", "Normal-tier continuous-scroll speed limit; speed-modifier branches are unchanged." },
                { "num.wheel-acceleration.title", "Wheel Acceleration" },
                { "num.wheel-acceleration.description", "How fast the wheel reaches max speed; set to 0 to disable acceleration." },

                { "action.activate.title", "Activate / Toggle Normal Mode" },
                { "action.activate.description", "Enter keyboard-mouse mode from idle; press again in normal mode to exit." },
                { "action.exit.title", "Exit to Idle Mode" },
                { "action.exit.description", "Exit immediately from normal, grid, level-2 hint and screen-selection modes." },
                { "action.clickdisable.title", "Exit After Left Click" },
                { "action.clickdisable.description", "Holds the left button while pressed; clicks and returns to idle on release." },
                { "action.passthroughexit.title", "Exit & Keep Original Shortcut" },
                { "action.passthroughexit.description", "Exit normal mode while letting the current app receive these shortcuts." },
                { "action.moveup.title", "Move Up" },
                { "action.moveup.description", "Continuous movement in normal mode; also used for edge, grid and window positioning." },
                { "action.movedown.title", "Move Down" },
                { "action.movedown.description", "Continuous movement in normal mode; also used for edge, grid and window positioning." },
                { "action.moveleft.title", "Move Left" },
                { "action.moveleft.description", "Continuous movement in normal mode; also used for edge, grid and window positioning." },
                { "action.moveright.title", "Move Right" },
                { "action.moveright.description", "Continuous movement in normal mode; also used for edge, grid and window positioning." },
                { "action.fast.title", "Fast Move" },
                { "action.fast.description", "Hold to raise mouse and wheel maximum speed and acceleration." },
                { "action.slow.title", "Slow Move" },
                { "action.slow.description", "Hold to lower mouse and wheel maximum speed." },
                { "action.superslow.title", "Super-Slow Move" },
                { "action.superslow.description", "Hold for fine positioning speed." },
                { "action.edge.title", "Screen Edge Mode" },
                { "action.edge.description", "Hold with arrow keys to jump to an edge of the current screen's usable area." },
                { "action.leftbutton.title", "Left Mouse Button" },
                { "action.leftbutton.description", "Supports hold and drag; Ctrl+click stays compatible without modifiers." },
                { "action.middlebutton.title", "Middle Mouse Button" },
                { "action.middlebutton.description", "Press and release map to the middle mouse button." },
                { "action.rightbutton.title", "Right Mouse Button" },
                { "action.rightbutton.description", "Supports hold and drag; Ctrl+click stays compatible without modifiers." },
                { "action.toggleleft.title", "Lock / Release Left Button" },
                { "action.toggleleft.description", "For long drags without holding a key down." },
                { "action.wheelup.title", "Scroll Up" },
                { "action.wheelup.description", "Hold to scroll, release to stop; supports combos and alternate keys." },
                { "action.wheeldown.title", "Scroll Down" },
                { "action.wheeldown.description", "Hold to scroll, release to stop; supports combos and alternate keys." },
                { "action.wheelleft.title", "Scroll Left" },
                { "action.wheelleft.description", "Can be set to a combo such as Shift + U." },
                { "action.wheelright.title", "Scroll Right" },
                { "action.wheelright.description", "Can be set to a combo such as Shift + O." },
                { "action.gridmode.title", "Screen Grid Mode" },
                { "action.gridmode.description", "Enter the grid; using the key again in the grid returns to normal mode." },
                { "action.windowmode.title", "Window Position Mode" },
                { "action.windowmode.description", "Hold the combo's modifier to enter; the main key jumps to the window center." },
                { "action.hintmode.title", "Screen Hint" },
                { "action.hintmode.description", "Show position labels on the active screen." },
                { "action.uihintmode.title", "UI Hint" },
                { "action.uihintmode.description", "Label controls exposed by Windows UI Automation in the active window." },
                { "action.hint2modifier.title", "Level-2 Hint Modifier" },
                { "action.hint2modifier.description", "Hold while a level-1 hint completes to enter a zoomed level-2 hint." },
                { "action.screenselection.title", "Screen Selection" },
                { "action.screenselection.description", "Show a label per monitor and move the mouse to it." },
                { "action.cancel.title", "Cancel / Back" },
                { "action.cancel.description", "Exit grid, hint, screen selection and UI hint." },
                { "action.hintback.title", "Hint Undo / Back" },
                { "action.hintback.description", "Undo label input, go back one hint level, or exit screen selection." },
                { "action.hint1keys.title", "Level-1 / UI Hint Keys" },
                { "action.hint1keys.description", "Generate level-1 screen hints at regular resolutions; also used for UI hints." },
                { "action.hint2keys.title", "Level-2 Hint Keys" },
                { "action.hint2keys.description", "Generate level-2 precision labels at regular resolutions." },
                { "action.extendedhint1keys.title", "Extended Level-1 Hint Keys" },
                { "action.extendedhint1keys.description", "40-key set used by 4K, QHD and ultrawide overlay configurations." },
                { "action.extendedhint2keys.title", "Extended Level-2 Hint Keys" },
                { "action.extendedhint2keys.description", "40-key set used for high-resolution level-2 hints." },
                { "action.screenhintkeys.title", "Monitor Label Keys" },
                { "action.screenhintkeys.description", "Assign labels in monitor order; up to nine shortcuts." },
                { "action.navigateback.title", "App Back" },
                { "action.navigateback.description", "Sends Alt + Left Arrow to the current app; focus mode disables output." },
                { "action.navigateforward.title", "App Forward" },
                { "action.navigateforward.description", "Sends Alt + Right Arrow to the current app; focus mode disables output." },
                { "action.arrowmodifier.title", "Arrow-Key Mapping Modifier" },
                { "action.arrowmodifier.description", "Hold to make movement keys emit system arrow keys; disabled in focus mode." },
                { "action.alttab.title", "Center After Alt-Tab" },
                { "action.alttab.description", "Move the mouse to the center of the newly active window after switching." },

                { "advanced.mode", "Mode / property scope" },
                { "advanced.section", "MouseMaster v91 Properties" },
                { "advanced.search", "Advanced property search results" },
                { "advanced.unset", "Unset (inherit or use the default)" },
                { "advanced.raw.description", "Raw v91 property; untouched values preserve their original comments and continuations." },
                { "advanced.add.key", "Full property key, e.g. hint1-mode.hint.grid-area" },
                { "advanced.add.value", "Property value or multiline expression" },
                { "advanced.add.button", "Add property" },
                { "advanced.property.hint-grid-area.title", "Hint Area Source" },
                { "advanced.property.hint-grid-area.description", "Select the region used by recursive and regular hint layout." },
                { "advanced.property.hint-grid-area-center.title", "Hint Area Center" },
                { "advanced.property.hint-grid-area-center.description", "Set the hint-area center; complex conditions stay in the raw editor." },
                { "advanced.property.hint-grid-area-width.title", "Hint Area Width Ratio" },
                { "advanced.property.hint-grid-area-width.description", "Scale the hint area width by its source region." },
                { "advanced.property.hint-grid-area-height.title", "Hint Area Height Ratio" },
                { "advanced.property.hint-grid-area-height.description", "Scale the hint area height by its source region." },
                { "advanced.property.hint-grid-cell-sizing.title", "Hint Cell Sizing" },
                { "advanced.property.hint-grid-cell-sizing.description", "Use fixed pixel cells or fit recursive cells to the grid." },
                { "advanced.property.hint-grid-max-rows.title", "Hint Max Rows" },
                { "advanced.property.hint-grid-max-rows.description", "Maximum number of rows in the recursive hint grid." },
                { "advanced.property.hint-grid-max-columns.title", "Hint Max Columns" },
                { "advanced.property.hint-grid-max-columns.description", "Maximum number of columns in the recursive hint grid." },
                { "advanced.property.hint-label-override.title", "Hint Label Override" },
                { "advanced.property.hint-label-override.description", "Use a custom key list for labels without changing selection keys." },
                { "advanced.property.hint-vertical-alignment.title", "Hint Font Vertical Alignment" },
                { "advanced.property.hint-vertical-alignment.description", "Align hint labels vertically inside their cells." },
                { "advanced.property.zoom-area-source.title", "Zoom Area Source" },
                { "advanced.property.zoom-area-source.description", "Choose proportional sizing or the last selected hint cell." },
                { "advanced.property.zoom-area-width.title", "Zoom Area Width Ratio" },
                { "advanced.property.zoom-area-width.description", "Scale the zoom area width by its source region." },
                { "advanced.property.zoom-area-height.title", "Zoom Area Height Ratio" },
                { "advanced.property.zoom-area-height.description", "Scale the zoom area height by its source region." },
                { "advanced.property.zoom-center.title", "Zoom Center" },
                { "advanced.property.zoom-center.description", "Set the center used by zoom." },
                { "advanced.property.zoom-percent.title", "Zoom Magnification" },
                { "advanced.property.zoom-percent.description", "Set the magnification; conditional expressions use the raw editor." },
                { "advanced.property.zoom-animation-enabled.title", "Enable Zoom Animation" },
                { "advanced.property.zoom-animation-enabled.description", "Enable or disable zoom transitions." },
                { "advanced.property.zoom-animation-easing.title", "Zoom Animation Easing" },
                { "advanced.property.zoom-animation-easing.description", "Set a named curve or numeric exponent for zoom animation." },
                { "advanced.property.zoom-animation-duration.title", "Zoom Animation Duration" },
                { "advanced.property.zoom-animation-duration.description", "Set zoom transition duration in milliseconds." },
                { "advanced.property.indicator-render-as-cursor.title", "Render Indicator As Cursor" },
                { "advanced.property.indicator-render-as-cursor.description", "Render the indicator through the system cursor." },
                { "advanced.property.indicator-enabled.title", "Enable Indicator" },
                { "advanced.property.indicator-enabled.description", "Enable or disable the indicator for the selected mode." },

                { "search.title", "Search Results" },
                { "search.description", "Actions matching \"{0}\"" },
                { "section.count.one", "{0} setting" },
                { "section.count.many", "{0} settings" },
                { "alttab.title", "Enable Auto-Center After Alt-Tab" },
                { "alttab.description", "Keeps other remaps but stops tracking window switches." },
                { "row.empty", "No matching actions found." },

                { "binding.none", "Click to set a shortcut" },
                { "binding.more", "  ·  {0} total" },
                { "binding.clearTip", "Clear all shortcuts for this action" },

                { "button.restore", "Restore Defaults" },
                { "button.reload", "Reload" },
                { "button.save", "Save & Apply" },
                { "button.preset", "Presets" },
                { "preset.ijkl", "IJKL layout (recommended)" },
                { "preset.wasd", "WASD layout" },
                { "msg.preset", "Switch Preset" },
                { "msg.preset.body", "mousemaster.properties will immediately be replaced by the preset \"{0}\"; unsaved GUI changes are lost.\n\nThe current file is first saved as mousemaster.properties.gui-backup." },
                { "msg.presetFail", "Failed to Switch Preset" },
                { "status.presetApplied", "Switched to preset \"{0}\"; the previous configuration is in the .gui-backup file." },
                { "status.presetFail", "Failed to switch preset: {0}" },

                { "status.loading", "Reading configuration…" },
                { "status.ready", "Connected to the configuration file; changes hot-reload after saving." },
                { "status.reloaded", "Configuration reloaded." },
                { "status.loadFail", "Failed to read the configuration file: {0}" },
                { "status.dirty", "There are unsaved changes." },
                { "status.updated", "Updated \"{0}\" (not saved yet)." },
                { "status.saved", "Saved and applied; MouseMaster reloads the configuration automatically." },
                { "status.saveFail", "Save failed: {0}" },
                { "status.restored", "Defaults restored; the previous configuration is in the .gui-backup file." },
                { "status.restoreFail", "Restore failed: {0}" },
                { "status.conflict", "Conflicts found; conflicting keys on older actions were cleared." },

                { "conflict.message", "Kept the new setting for \"{0}\" and cleared conflicts: {1}" },
                { "conflict.detail", "{1} from \"{0}\"" },
                { "conflict.joinChords", ", " },
                { "conflict.joinDetails", "; " },

                { "msg.noSet", "Cannot Set Shortcut" },
                { "msg.conflict", "Key Conflicts Resolved Automatically" },
                { "msg.readFail", "Failed to Read Configuration" },
                { "msg.external", "External Changes Detected" },
                { "msg.external.body", "The configuration file changed outside this program. Merge the current GUI settings into the latest file?" },
                { "msg.saveFail", "Failed to Save Configuration" },
                { "msg.discard", "Discard Unsaved Changes" },
                { "msg.discard.body", "Reloading discards unsaved GUI changes. Continue?" },
                { "msg.restore", "Restore Default Settings" },
                { "msg.restore.body", "mousemaster.properties will immediately be restored to the configurator's built-in defaults.\n\nThe current file is first saved as mousemaster.properties.gui-backup." },
                { "msg.restoreFail", "Failed to Restore Defaults" },
                { "msg.unsaved", "Unsaved Changes" },
                { "msg.unsaved.body", "There are unsaved changes. Close anyway?" },

                { "error.fatal", "MouseMaster Configurator Error" },
                { "error.unknown", "An unknown error occurred." },
                { "error.noConfig", "mousemaster.properties was not found." },

                { "dialog.title", "Set Shortcut" },
                { "dialog.capture", "Click, then press the shortcut" },
                { "dialog.capturing", "Press a shortcut…" },
                { "dialog.hintModifiers", "Ctrl, Shift, Alt and Win combos are supported; release a modifier alone to bind the modifier itself." },
                { "dialog.hintSingle", "This action supports a single key only." },
                { "dialog.hintListening", "Listening… Esc, Tab and Enter can also be used directly as shortcuts." },
                { "dialog.hintReserved", "F24 is reserved by the configurator to mark cleared bindings; choose another key." },
                { "dialog.hintRejectCombo", "Single keys only; release the modifiers and try again." },
                { "dialog.captureMore", "Add Another Shortcut" },
                { "dialog.captureRedo", "Set Shortcut Again" },
                { "dialog.hintMore", "You can keep adding alternates; conflicts are resolved on save." },
                { "dialog.hintDone", "Conflicts are checked and resolved on save." },
                { "dialog.remove", "Remove Selected" },
                { "dialog.clear", "Clear All" },
                { "dialog.cancel", "Cancel" },
                { "dialog.save", "Use These Shortcuts" },
                { "dialog.modifierPending", "{0} (release to use)" },

                { "engine.activateRequired", "At least one activation shortcut is required." },
                { "engine.windowModifier", "Window position mode requires at least one modifier." },
                { "engine.altTabModifier", "Auto-center after Alt-Tab requires a shortcut with a modifier." },
                { "engine.range", "{0} must be between {1} and {2}." },
                { "engine.singleOnly", "{0} supports single keys only, no modifier combos." },
                { "engine.required", "{0} is required and cannot be cleared." },
                { "engine.choice", "{0} must be one of: {1}." },
                { "engine.boolean", "{0} must be true or false." },
                { "engine.color", "{0} must be a #RRGGBB or #RRGGBBAA color." },
                { "engine.variableName", "Variable name \"{0}\" is invalid, reserved or conflicts with a key." },
                { "engine.virtualKey", "Virtual-key name \"{0}\" is invalid." },
                { "engine.uiHintArea", "UI hints cannot set area width, height or center properties." },
                { "engine.uiHintSource", "UI hint area source cannot be last-selected-hint-cell." },
                { "engine.advancedRequired", "Both an advanced property key and value are required." },
                { "engine.advancedKey", "Only v91 hint, zoom, indicator, decoration, variable or virtual-key properties can be added." },
                { "engine.advancedDuplicate", "That advanced property already exists; edit its existing row." },
                { "msg.advanced", "Advanced Property Edit Failed" }
            };

        private static readonly Dictionary<string, string> Vietnamese =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "app.title", "Trình cấu hình MouseMaster" },
                { "sidebar.subtitle", "Trình cấu hình" },
                { "sidebar.file", "Tệp cấu hình hiện tại" },
                { "search.cue", "Tìm thao tác hoặc mô tả" },

                { "focus.title", "Chế độ tập trung" },
                { "focus.on", "Đã bật: chế độ thường và các chế độ con nuốt toàn bộ sự kiện bàn phím" },
                { "focus.off", "Khi kích hoạt, nuốt toàn bộ sự kiện bàn phím và tắt các macro gửi ra ngoài" },

                { "category.general.title", "Chung" },
                { "category.general.description", "Kích hoạt, thoát và hành vi toàn cục" },
                { "category.movement.title", "Di chuyển" },
                { "category.movement.description", "Hướng, tốc độ và định vị theo mép" },
                { "category.mouse.title", "Chuột và con lăn" },
                { "category.mouse.description", "Nhấp, kéo thả và cuộn bốn hướng" },
                { "category.modes.title", "Chế độ định vị" },
                { "category.modes.description", "Lưới, cửa sổ, hint và nhiều màn hình" },
                { "category.hints.title", "Phím Hint" },
                { "category.hints.description", "Phím chọn nhãn và phím hoàn tác" },
                { "category.automation.title", "Ánh xạ phím" },
                { "category.automation.description", "Lùi/tiến, phím mũi tên và Alt-Tab" },
                { "category.advanced.title", "Nâng cao v91" },
                { "category.advanced.description", "Hint đệ quy, trang trí, phạm vi UI hint, zoom và biến" },

                { "num.mouse-max-velocity.title", "Tốc độ chuột tối đa" },
                { "num.mouse-max-velocity.description", "Giới hạn tốc độ di chuyển liên tục ở mức thường; các nhánh chậm, nhanh và siêu chậm giữ nguyên." },
                { "num.mouse-acceleration.title", "Gia tốc chuột" },
                { "num.mouse-acceleration.description", "Tốc độ đạt mức tối đa ở mức thường nhanh hay chậm; đặt 0 để tắt gia tốc." },
                { "num.wheel-max-velocity.title", "Tốc độ con lăn tối đa" },
                { "num.wheel-max-velocity.description", "Giới hạn tốc độ cuộn liên tục ở mức thường; các nhánh phím điều chỉnh tốc độ giữ nguyên." },
                { "num.wheel-acceleration.title", "Gia tốc con lăn" },
                { "num.wheel-acceleration.description", "Tốc độ con lăn đạt mức tối đa nhanh hay chậm; đặt 0 để tắt gia tốc." },

                { "action.activate.title", "Kích hoạt / bật tắt chế độ thường" },
                { "action.activate.description", "Vào chế độ chuột bằng bàn phím từ trạng thái nghỉ; nhấn lại trong chế độ thường để thoát." },
                { "action.exit.title", "Thoát về chế độ nghỉ" },
                { "action.exit.description", "Thoát ngay từ chế độ thường, lưới, hint cấp 2 và chọn màn hình." },
                { "action.clickdisable.title", "Thoát sau khi nhấp trái" },
                { "action.clickdisable.description", "Giữ nút trái khi đang nhấn; thả ra thì nhấp và quay về chế độ nghỉ." },
                { "action.passthroughexit.title", "Thoát và giữ phím tắt gốc" },
                { "action.passthroughexit.description", "Thoát chế độ thường nhưng vẫn để ứng dụng hiện tại nhận các phím tắt này." },
                { "action.moveup.title", "Di chuyển lên" },
                { "action.moveup.description", "Di chuyển liên tục ở chế độ thường; cũng dùng để định vị theo mép, lưới và cửa sổ." },
                { "action.movedown.title", "Di chuyển xuống" },
                { "action.movedown.description", "Di chuyển liên tục ở chế độ thường; cũng dùng để định vị theo mép, lưới và cửa sổ." },
                { "action.moveleft.title", "Di chuyển sang trái" },
                { "action.moveleft.description", "Di chuyển liên tục ở chế độ thường; cũng dùng để định vị theo mép, lưới và cửa sổ." },
                { "action.moveright.title", "Di chuyển sang phải" },
                { "action.moveright.description", "Di chuyển liên tục ở chế độ thường; cũng dùng để định vị theo mép, lưới và cửa sổ." },
                { "action.fast.title", "Di chuyển nhanh" },
                { "action.fast.description", "Giữ để tăng tốc độ tối đa và gia tốc của chuột và con lăn." },
                { "action.slow.title", "Di chuyển chậm" },
                { "action.slow.description", "Giữ để giảm tốc độ tối đa của chuột và con lăn." },
                { "action.superslow.title", "Di chuyển siêu chậm" },
                { "action.superslow.description", "Giữ để định vị chính xác ở tốc độ rất thấp." },
                { "action.edge.title", "Chế độ mép màn hình" },
                { "action.edge.description", "Giữ cùng phím mũi tên để nhảy tới mép vùng khả dụng của màn hình hiện tại." },
                { "action.leftbutton.title", "Nút chuột trái" },
                { "action.leftbutton.description", "Hỗ trợ giữ và kéo; Ctrl+nhấp vẫn tương thích khi không có phím bổ trợ." },
                { "action.middlebutton.title", "Nút chuột giữa" },
                { "action.middlebutton.description", "Nhấn và thả tương ứng với nút chuột giữa." },
                { "action.rightbutton.title", "Nút chuột phải" },
                { "action.rightbutton.description", "Hỗ trợ giữ và kéo; Ctrl+nhấp vẫn tương thích khi không có phím bổ trợ." },
                { "action.toggleleft.title", "Khóa / thả nút trái" },
                { "action.toggleleft.description", "Dùng khi kéo dài mà không cần giữ phím." },
                { "action.wheelup.title", "Cuộn lên" },
                { "action.wheelup.description", "Giữ để cuộn, thả để dừng; hỗ trợ tổ hợp phím và phím thay thế." },
                { "action.wheeldown.title", "Cuộn xuống" },
                { "action.wheeldown.description", "Giữ để cuộn, thả để dừng; hỗ trợ tổ hợp phím và phím thay thế." },
                { "action.wheelleft.title", "Cuộn sang trái" },
                { "action.wheelleft.description", "Có thể đặt thành tổ hợp như Shift + U." },
                { "action.wheelright.title", "Cuộn sang phải" },
                { "action.wheelright.description", "Có thể đặt thành tổ hợp như Shift + O." },
                { "action.gridmode.title", "Chế độ lưới màn hình" },
                { "action.gridmode.description", "Vào lưới; dùng lại phím này trong lưới sẽ về chế độ thường." },
                { "action.windowmode.title", "Chế độ vị trí cửa sổ" },
                { "action.windowmode.description", "Giữ phím bổ trợ của tổ hợp để vào; phím chính nhảy tới tâm cửa sổ." },
                { "action.hintmode.title", "Hint màn hình" },
                { "action.hintmode.description", "Hiện nhãn vị trí trên màn hình đang dùng." },
                { "action.uihintmode.title", "UI Hint" },
                { "action.uihintmode.description", "Gắn nhãn các điều khiển mà Windows UI Automation cung cấp trong cửa sổ đang dùng." },
                { "action.hint2modifier.title", "Phím bổ trợ hint cấp 2" },
                { "action.hint2modifier.description", "Giữ khi hoàn tất hint cấp 1 để vào hint cấp 2 có phóng to." },
                { "action.screenselection.title", "Chọn màn hình" },
                { "action.screenselection.description", "Hiện một nhãn cho mỗi màn hình và đưa chuột tới đó." },
                { "action.cancel.title", "Hủy / quay lại" },
                { "action.cancel.description", "Thoát lưới, hint, chọn màn hình và UI hint." },
                { "action.hintback.title", "Hoàn tác / lùi hint" },
                { "action.hintback.description", "Hoàn tác nhãn đã nhập, lùi một cấp hint hoặc thoát chọn màn hình." },
                { "action.hint1keys.title", "Phím hint cấp 1 / UI hint" },
                { "action.hint1keys.description", "Tạo hint màn hình cấp 1 ở độ phân giải thông thường; cũng dùng cho UI hint." },
                { "action.hint2keys.title", "Phím hint cấp 2" },
                { "action.hint2keys.description", "Tạo nhãn chính xác cấp 2 ở độ phân giải thông thường." },
                { "action.extendedhint1keys.title", "Phím hint cấp 1 mở rộng" },
                { "action.extendedhint1keys.description", "Bộ 40 phím dùng cho cấu hình overlay 4K, QHD và màn hình siêu rộng." },
                { "action.extendedhint2keys.title", "Phím hint cấp 2 mở rộng" },
                { "action.extendedhint2keys.description", "Bộ 40 phím dùng cho hint cấp 2 ở độ phân giải cao." },
                { "action.screenhintkeys.title", "Phím nhãn màn hình" },
                { "action.screenhintkeys.description", "Gán nhãn theo thứ tự màn hình; tối đa chín phím tắt." },
                { "action.navigateback.title", "Lùi trong ứng dụng" },
                { "action.navigateback.description", "Gửi Alt + Mũi tên trái tới ứng dụng hiện tại; chế độ tập trung tắt việc gửi." },
                { "action.navigateforward.title", "Tiến trong ứng dụng" },
                { "action.navigateforward.description", "Gửi Alt + Mũi tên phải tới ứng dụng hiện tại; chế độ tập trung tắt việc gửi." },
                { "action.arrowmodifier.title", "Phím bổ trợ ánh xạ mũi tên" },
                { "action.arrowmodifier.description", "Giữ để các phím di chuyển phát ra phím mũi tên hệ thống; tắt trong chế độ tập trung." },
                { "action.alttab.title", "Căn giữa sau Alt-Tab" },
                { "action.alttab.description", "Đưa chuột tới tâm cửa sổ vừa được kích hoạt sau khi chuyển cửa sổ." },

                { "advanced.mode", "Chế độ / phạm vi thuộc tính" },
                { "advanced.section", "Thuộc tính MouseMaster v91" },
                { "advanced.search", "Kết quả tìm thuộc tính nâng cao" },
                { "advanced.unset", "Chưa đặt (kế thừa hoặc dùng mặc định)" },
                { "advanced.raw.description", "Thuộc tính v91 thô; giá trị chưa chỉnh sẽ giữ nguyên chú thích và phần nối dòng gốc." },
                { "advanced.add.key", "Khóa thuộc tính đầy đủ, ví dụ hint1-mode.hint.grid-area" },
                { "advanced.add.value", "Giá trị thuộc tính hoặc biểu thức nhiều dòng" },
                { "advanced.add.button", "Thêm thuộc tính" },
                { "advanced.property.hint-grid-area.title", "Nguồn vùng hint" },
                { "advanced.property.hint-grid-area.description", "Chọn vùng dùng cho bố cục hint đệ quy và hint thường." },
                { "advanced.property.hint-grid-area-center.title", "Tâm vùng hint" },
                { "advanced.property.hint-grid-area-center.description", "Đặt tâm vùng hint; điều kiện phức tạp để trong trình sửa thô." },
                { "advanced.property.hint-grid-area-width.title", "Tỷ lệ chiều rộng vùng hint" },
                { "advanced.property.hint-grid-area-width.description", "Co giãn chiều rộng vùng hint theo vùng nguồn." },
                { "advanced.property.hint-grid-area-height.title", "Tỷ lệ chiều cao vùng hint" },
                { "advanced.property.hint-grid-area-height.description", "Co giãn chiều cao vùng hint theo vùng nguồn." },
                { "advanced.property.hint-grid-cell-sizing.title", "Kích thước ô hint" },
                { "advanced.property.hint-grid-cell-sizing.description", "Dùng ô cố định theo pixel hoặc ô đệ quy vừa khít lưới." },
                { "advanced.property.hint-grid-max-rows.title", "Số hàng hint tối đa" },
                { "advanced.property.hint-grid-max-rows.description", "Số hàng tối đa của lưới hint đệ quy." },
                { "advanced.property.hint-grid-max-columns.title", "Số cột hint tối đa" },
                { "advanced.property.hint-grid-max-columns.description", "Số cột tối đa của lưới hint đệ quy." },
                { "advanced.property.hint-label-override.title", "Ghi đè nhãn hint" },
                { "advanced.property.hint-label-override.description", "Dùng danh sách phím tùy chỉnh cho nhãn mà không đổi phím chọn." },
                { "advanced.property.hint-vertical-alignment.title", "Căn dọc phông chữ hint" },
                { "advanced.property.hint-vertical-alignment.description", "Căn nhãn hint theo chiều dọc trong ô." },
                { "advanced.property.zoom-area-source.title", "Nguồn vùng zoom" },
                { "advanced.property.zoom-area-source.description", "Chọn kích thước theo tỷ lệ hoặc ô hint được chọn gần nhất." },
                { "advanced.property.zoom-area-width.title", "Tỷ lệ chiều rộng vùng zoom" },
                { "advanced.property.zoom-area-width.description", "Co giãn chiều rộng vùng zoom theo vùng nguồn." },
                { "advanced.property.zoom-area-height.title", "Tỷ lệ chiều cao vùng zoom" },
                { "advanced.property.zoom-area-height.description", "Co giãn chiều cao vùng zoom theo vùng nguồn." },
                { "advanced.property.zoom-center.title", "Tâm zoom" },
                { "advanced.property.zoom-center.description", "Đặt tâm dùng cho zoom." },
                { "advanced.property.zoom-percent.title", "Độ phóng đại zoom" },
                { "advanced.property.zoom-percent.description", "Đặt độ phóng đại; biểu thức điều kiện dùng trình sửa thô." },
                { "advanced.property.zoom-animation-enabled.title", "Bật hiệu ứng zoom" },
                { "advanced.property.zoom-animation-enabled.description", "Bật hoặc tắt chuyển động khi zoom." },
                { "advanced.property.zoom-animation-easing.title", "Đường cong hiệu ứng zoom" },
                { "advanced.property.zoom-animation-easing.description", "Đặt đường cong có tên hoặc số mũ cho hiệu ứng zoom." },
                { "advanced.property.zoom-animation-duration.title", "Thời lượng hiệu ứng zoom" },
                { "advanced.property.zoom-animation-duration.description", "Đặt thời lượng chuyển zoom theo mili giây." },
                { "advanced.property.indicator-render-as-cursor.title", "Vẽ indicator như con trỏ" },
                { "advanced.property.indicator-render-as-cursor.description", "Vẽ indicator thông qua con trỏ hệ thống." },
                { "advanced.property.indicator-enabled.title", "Bật indicator" },
                { "advanced.property.indicator-enabled.description", "Bật hoặc tắt indicator cho chế độ đang chọn." },

                { "search.title", "Kết quả tìm kiếm" },
                { "search.description", "Các thao tác khớp \"{0}\"" },
                { "section.count.one", "{0} thiết lập" },
                { "section.count.many", "{0} thiết lập" },
                { "alttab.title", "Bật tự căn giữa sau Alt-Tab" },
                { "alttab.description", "Giữ các ánh xạ khác nhưng ngừng theo dõi việc chuyển cửa sổ." },
                { "row.empty", "Không tìm thấy thao tác phù hợp." },

                { "binding.none", "Nhấp để đặt phím tắt" },
                { "binding.more", "  ·  tổng {0}" },
                { "binding.clearTip", "Xóa mọi phím tắt của thao tác này" },

                { "button.restore", "Khôi phục mặc định" },
                { "button.reload", "Tải lại" },
                { "button.save", "Lưu và áp dụng" },
                { "button.preset", "Cấu hình mẫu" },
                { "preset.ijkl", "Bố cục IJKL (khuyến nghị)" },
                { "preset.wasd", "Bố cục WASD" },
                { "msg.preset", "Chuyển cấu hình mẫu" },
                { "msg.preset.body", "mousemaster.properties sẽ được thay ngay bằng cấu hình mẫu \"{0}\"; các thay đổi GUI chưa lưu sẽ mất.\n\nTệp hiện tại được lưu trước thành mousemaster.properties.gui-backup." },
                { "msg.presetFail", "Không chuyển được cấu hình mẫu" },
                { "status.presetApplied", "Đã chuyển sang cấu hình mẫu \"{0}\"; cấu hình trước đó nằm trong tệp .gui-backup." },
                { "status.presetFail", "Chuyển cấu hình mẫu thất bại: {0}" },

                { "status.loading", "Đang đọc cấu hình…" },
                { "status.ready", "Đã kết nối tệp cấu hình; thay đổi sẽ tự nạp lại sau khi lưu." },
                { "status.reloaded", "Đã tải lại cấu hình." },
                { "status.loadFail", "Không đọc được tệp cấu hình: {0}" },
                { "status.dirty", "Có thay đổi chưa lưu." },
                { "status.updated", "Đã cập nhật \"{0}\" (chưa lưu)." },
                { "status.saved", "Đã lưu và áp dụng; MouseMaster sẽ tự nạp lại cấu hình." },
                { "status.saveFail", "Lưu thất bại: {0}" },
                { "status.restored", "Đã khôi phục mặc định; cấu hình trước đó nằm trong tệp .gui-backup." },
                { "status.restoreFail", "Khôi phục thất bại: {0}" },
                { "status.conflict", "Phát hiện xung đột; các phím xung đột ở thao tác cũ đã bị xóa." },

                { "conflict.message", "Giữ thiết lập mới cho \"{0}\" và xóa các xung đột: {1}" },
                { "conflict.detail", "{1} từ \"{0}\"" },
                { "conflict.joinChords", ", " },
                { "conflict.joinDetails", "; " },

                { "msg.noSet", "Không thể đặt phím tắt" },
                { "msg.conflict", "Đã tự động xử lý xung đột phím" },
                { "msg.readFail", "Không đọc được cấu hình" },
                { "msg.external", "Phát hiện thay đổi từ bên ngoài" },
                { "msg.external.body", "Tệp cấu hình đã bị thay đổi bên ngoài chương trình này. Gộp các thiết lập GUI hiện tại vào tệp mới nhất?" },
                { "msg.saveFail", "Không lưu được cấu hình" },
                { "msg.discard", "Bỏ thay đổi chưa lưu" },
                { "msg.discard.body", "Tải lại sẽ bỏ các thay đổi GUI chưa lưu. Tiếp tục?" },
                { "msg.restore", "Khôi phục thiết lập mặc định" },
                { "msg.restore.body", "mousemaster.properties sẽ được khôi phục ngay về mặc định tích hợp của trình cấu hình.\n\nTệp hiện tại được lưu trước thành mousemaster.properties.gui-backup." },
                { "msg.restoreFail", "Không khôi phục được mặc định" },
                { "msg.unsaved", "Thay đổi chưa lưu" },
                { "msg.unsaved.body", "Có thay đổi chưa lưu. Vẫn đóng?" },

                { "error.fatal", "Lỗi trình cấu hình MouseMaster" },
                { "error.unknown", "Đã xảy ra lỗi không xác định." },
                { "error.noConfig", "Không tìm thấy mousemaster.properties." },

                { "dialog.title", "Đặt phím tắt" },
                { "dialog.capture", "Nhấp rồi nhấn phím tắt" },
                { "dialog.capturing", "Hãy nhấn phím tắt…" },
                { "dialog.hintModifiers", "Hỗ trợ tổ hợp Ctrl, Shift, Alt và Win; thả riêng một phím bổ trợ để gán chính phím đó." },
                { "dialog.hintSingle", "Thao tác này chỉ hỗ trợ một phím đơn." },
                { "dialog.hintListening", "Đang lắng nghe… Esc, Tab và Enter cũng có thể dùng trực tiếp làm phím tắt." },
                { "dialog.hintReserved", "F24 được trình cấu hình dành riêng để đánh dấu phím đã xóa; hãy chọn phím khác." },
                { "dialog.hintRejectCombo", "Chỉ nhận phím đơn; hãy thả các phím bổ trợ rồi thử lại." },
                { "dialog.captureMore", "Thêm phím tắt khác" },
                { "dialog.captureRedo", "Đặt lại phím tắt" },
                { "dialog.hintMore", "Bạn có thể thêm các phím thay thế; xung đột sẽ được xử lý khi lưu." },
                { "dialog.hintDone", "Xung đột sẽ được kiểm tra và xử lý khi lưu." },
                { "dialog.remove", "Xóa mục đã chọn" },
                { "dialog.clear", "Xóa tất cả" },
                { "dialog.cancel", "Hủy" },
                { "dialog.save", "Dùng các phím tắt này" },
                { "dialog.modifierPending", "{0} (thả để dùng)" },

                { "engine.activateRequired", "Cần ít nhất một phím tắt kích hoạt." },
                { "engine.windowModifier", "Chế độ vị trí cửa sổ cần ít nhất một phím bổ trợ." },
                { "engine.altTabModifier", "Tự căn giữa sau Alt-Tab cần phím tắt có phím bổ trợ." },
                { "engine.range", "{0} phải nằm trong khoảng {1} đến {2}." },
                { "engine.singleOnly", "{0} chỉ hỗ trợ phím đơn, không dùng tổ hợp có phím bổ trợ." },
                { "engine.required", "{0} là bắt buộc và không thể xóa trống." },
                { "engine.choice", "{0} phải là một trong: {1}." },
                { "engine.boolean", "{0} phải là true hoặc false." },
                { "engine.color", "{0} phải là màu dạng #RRGGBB hoặc #RRGGBBAA." },
                { "engine.variableName", "Tên biến \"{0}\" không hợp lệ, bị dành riêng hoặc trùng với một khóa." },
                { "engine.virtualKey", "Tên phím ảo \"{0}\" không hợp lệ." },
                { "engine.uiHintArea", "UI hint không thể đặt thuộc tính chiều rộng, chiều cao hoặc tâm của vùng." },
                { "engine.uiHintSource", "Nguồn vùng của UI hint không thể là ô hint được chọn gần nhất." },
                { "engine.advancedRequired", "Cần nhập cả khóa và giá trị của thuộc tính nâng cao." },
                { "engine.advancedKey", "Chỉ có thể thêm thuộc tính v91 về hint, zoom, indicator, decoration, biến hoặc phím ảo." },
                { "engine.advancedDuplicate", "Thuộc tính nâng cao này đã tồn tại; hãy sửa dòng hiện có." },
                { "msg.advanced", "Sửa thuộc tính nâng cao thất bại" }
            };
    }
}
