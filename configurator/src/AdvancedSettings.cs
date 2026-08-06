using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace MouseMasterConfigurator
{
    internal enum AdvancedValueKind
    {
        Text,
        Choice,
        Boolean,
        Integer,
        Decimal,
        Color,
        KeyList
    }

    internal sealed class AdvancedPropertyDefinition
    {
        public AdvancedPropertyDefinition(
            string suffix,
            string id,
            AdvancedValueKind kind,
            double minimum,
            double maximum,
            params string[] choices)
        {
            Suffix = suffix;
            Id = id;
            Kind = kind;
            Minimum = minimum;
            Maximum = maximum;
            Choices = choices ?? new string[0];
        }

        public string Suffix { get; private set; }
        public string Id { get; private set; }
        public AdvancedValueKind Kind { get; private set; }
        public double Minimum { get; private set; }
        public double Maximum { get; private set; }
        public string[] Choices { get; private set; }

        public string Title
        {
            get { return L10n.T("advanced.property." + Id + ".title"); }
        }

        public string Description
        {
            get { return L10n.T("advanced.property." + Id + ".description"); }
        }
    }

    internal sealed class AdvancedPropertyValue
    {
        public AdvancedPropertyValue(string key, string originalValue, bool originalPresent)
        {
            Key = key;
            OriginalValue = originalValue;
            OriginalPresent = originalPresent;
            Value = originalValue;
            Removed = false;
            Changed = false;
        }

        public string Key { get; private set; }
        public string OriginalValue { get; private set; }
        public bool OriginalPresent { get; private set; }
        public string Value { get; private set; }
        public bool Removed { get; private set; }
        public bool Changed { get; private set; }

        public string CurrentValue
        {
            get { return Removed ? null : Value; }
        }

        public void SetValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Remove();
                return;
            }

            Value = value.Trim();
            Removed = false;
            Changed = !OriginalPresent ||
                !string.Equals(Value, OriginalValue, StringComparison.Ordinal);
        }

        public void Remove()
        {
            Value = null;
            Removed = true;
            Changed = OriginalPresent;
        }

        public AdvancedPropertyValue Clone()
        {
            var clone = new AdvancedPropertyValue(Key, OriginalValue, OriginalPresent)
            {
                Value = Value,
                Removed = Removed,
                Changed = Changed
            };
            return clone;
        }
    }

    internal sealed class AdvancedConfiguratorState
    {
        private readonly Dictionary<string, AdvancedPropertyValue> properties =
            new Dictionary<string, AdvancedPropertyValue>(StringComparer.OrdinalIgnoreCase);
        private readonly List<string> propertyOrder = new List<string>();
        private readonly List<string> modes = new List<string>();

        public IList<AdvancedPropertyValue> Properties
        {
            get
            {
                return propertyOrder
                    .Select(delegate(string key) { return properties[key]; })
                    .ToList()
                    .AsReadOnly();
            }
        }

        public IList<string> Modes
        {
            get { return modes.AsReadOnly(); }
        }

        public AdvancedPropertyValue GetProperty(string key)
        {
            AdvancedPropertyValue value;
            return properties.TryGetValue(key, out value) ? value : null;
        }

        public AdvancedPropertyValue GetOrCreate(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Advanced property key cannot be blank.", "key");

            AdvancedPropertyValue value;
            if (properties.TryGetValue(key, out value))
                return value;

            value = new AdvancedPropertyValue(key, null, false);
            properties[key] = value;
            propertyOrder.Add(key);
            AddModeForKey(key);
            return value;
        }

        public void SetProperty(string key, string value)
        {
            GetOrCreate(key).SetValue(value);
        }

        public void RemoveProperty(string key)
        {
            GetOrCreate(key).Remove();
        }

        public IEnumerable<AdvancedPropertyValue> ChangedProperties()
        {
            return Properties.Where(delegate(AdvancedPropertyValue value) { return value.Changed; });
        }

        public IEnumerable<AdvancedPropertyValue> PropertiesForMode(string mode)
        {
            if (string.Equals(mode, AdvancedPropertyCatalog.AllModes, StringComparison.Ordinal))
                return Properties;
            return Properties.Where(
                delegate(AdvancedPropertyValue value)
                {
                    return string.Equals(ModeName(value.Key), mode, StringComparison.OrdinalIgnoreCase) ||
                           IsGlobalKey(value.Key);
                });
        }

        public static AdvancedConfiguratorState FromDocument(ConfigDocument document)
        {
            var state = new AdvancedConfiguratorState();
            foreach (KeyValuePair<string, string> property in document.ActiveProperties())
            {
                if (!AdvancedPropertyCatalog.IsAdvancedPropertyKey(property.Key))
                    continue;
                state.AddExisting(property.Key, property.Value);
            }
            return state;
        }

        public AdvancedConfiguratorState Clone()
        {
            var clone = new AdvancedConfiguratorState();
            foreach (string key in propertyOrder)
            {
                clone.properties[key] = properties[key].Clone();
                clone.propertyOrder.Add(key);
            }
            clone.modes.AddRange(modes);
            return clone;
        }

        public static string ModeName(string key)
        {
            int separator = key.IndexOf('.');
            return separator > 0 ? key.Substring(0, separator) : string.Empty;
        }

        public static bool IsGlobalKey(string key)
        {
            return string.Equals(key, "virtual-keys", StringComparison.OrdinalIgnoreCase) ||
                   key.StartsWith("variable.", StringComparison.OrdinalIgnoreCase);
        }

        private void AddExisting(string key, string value)
        {
            if (properties.ContainsKey(key))
                return;
            properties[key] = new AdvancedPropertyValue(key, value, true);
            propertyOrder.Add(key);
            AddModeForKey(key);
        }

        private void AddModeForKey(string key)
        {
            if (IsGlobalKey(key))
                return;
            string mode = ModeName(key);
            if (mode.Length > 0 && !modes.Contains(mode, StringComparer.OrdinalIgnoreCase))
                modes.Add(mode);
        }
    }

    internal static class AdvancedPropertyCatalog
    {
        public const string AllModes = "(all modes)";

        private static readonly string[] DecorationPrefixes =
        {
            "decoration",
            "subdecoration",
            "subsubdecoration"
        };

        private static readonly IList<AdvancedPropertyDefinition> definitions =
            BuildDefinitions();

        public static IList<AdvancedPropertyDefinition> Definitions
        {
            get { return definitions; }
        }

        public static bool IsAdvancedPropertyKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return false;
            if (string.Equals(key, "virtual-keys", StringComparison.OrdinalIgnoreCase) ||
                key.StartsWith("variable.", StringComparison.OrdinalIgnoreCase))
                return true;

            string[] markers =
            {
                ".hint.",
                ".zoom.",
                ".indicator.",
                ".decoration-",
                ".subdecoration-",
                ".subsubdecoration-",
                ".set-variable.",
                ".unset-variable.",
                ".reset-variables",
                ".clear-variables"
            };
            return markers.Any(
                delegate(string marker)
                {
                    return key.IndexOf(marker, StringComparison.OrdinalIgnoreCase) >= 0;
                });
        }

        public static AdvancedPropertyDefinition Find(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return null;

            foreach (AdvancedPropertyDefinition definition in definitions)
            {
                string marker = "." + definition.Suffix;
                int index = key.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
                if (index < 0)
                    continue;
                int end = index + marker.Length;
                if (end == key.Length || key[end] == '.')
                    return definition;
            }
            return null;
        }

        public static IEnumerable<string> TemplateKeys(string mode)
        {
            foreach (AdvancedPropertyDefinition definition in definitions)
                yield return mode + "." + definition.Suffix;
        }

        public static bool IsSimpleValue(string value)
        {
            return !string.IsNullOrWhiteSpace(value) &&
                   value.IndexOf('|') < 0 &&
                   value.IndexOf("->", StringComparison.Ordinal) < 0 &&
                   value.IndexOf('{') < 0 &&
                   value.IndexOf('}') < 0;
        }

        public static bool IsVariableName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) &&
                   Regex.IsMatch(name, "^[a-zA-Z][a-zA-Z0-9_]*$");
        }

        public static bool IsVirtualKeyName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) &&
                   Regex.IsMatch(name, "^[a-zA-Z][a-zA-Z0-9_-]*$");
        }

        private static IList<AdvancedPropertyDefinition> BuildDefinitions()
        {
            var result = new List<AdvancedPropertyDefinition>
            {
                Definition("hint.type", "hint-type", AdvancedValueKind.Choice, 0, 0, "grid", "ui", "position-history"),
                Definition("hint.grid-area", "hint-grid-area", AdvancedValueKind.Choice, 0, 0, "active-window", "active-screen", "all-screens", "last-selected-hint-cell"),
                Definition("hint.grid-area-center", "hint-grid-area-center", AdvancedValueKind.Choice, 0, 0, "screen-center", "mouse", "last-selected-hint", "active-window-center"),
                Definition("hint.grid-area-width-percent", "hint-grid-area-width", AdvancedValueKind.Decimal, 0.000001, 100),
                Definition("hint.grid-area-height-percent", "hint-grid-area-height", AdvancedValueKind.Decimal, 0.000001, 100),
                Definition("hint.grid-cell-sizing", "hint-grid-cell-sizing", AdvancedValueKind.Choice, 0, 0, "fixed", "fit"),
                Definition("hint.grid-max-row-count", "hint-grid-max-rows", AdvancedValueKind.Integer, 1, 200),
                Definition("hint.grid-max-column-count", "hint-grid-max-columns", AdvancedValueKind.Integer, 1, 200),
                Definition("hint.label-override", "hint-label-override", AdvancedValueKind.KeyList, 0, 0),
                Definition("hint.font-vertical-alignment", "hint-vertical-alignment", AdvancedValueKind.Choice, 0, 0, "baseline", "middle"),
                Definition("hint.font-name", "hint-font-name", AdvancedValueKind.Text, 0, 0),
                Definition(
                    "hint.font-weight",
                    "hint-font-weight",
                    AdvancedValueKind.Choice,
                    0,
                    0,
                    "thin",
                    "extra-light",
                    "light",
                    "normal",
                    "medium",
                    "demi-bold",
                    "bold",
                    "extra-bold",
                    "black"),
                Definition("hint.font-size", "hint-font-size", AdvancedValueKind.Decimal, 0, 1000),
                Definition("hint.font-color", "hint-font-color", AdvancedValueKind.Color, 0, 0),
                Definition("hint.font-opacity", "hint-font-opacity", AdvancedValueKind.Decimal, 0, 1),
                Definition("hint.font-spacing-percent", "hint-font-spacing", AdvancedValueKind.Decimal, 0, 1),
                Definition("hint.font-outline-thickness", "hint-font-outline-thickness", AdvancedValueKind.Decimal, 0, 1000),
                Definition("hint.font-outline-color", "hint-font-outline-color", AdvancedValueKind.Color, 0, 0),
                Definition("hint.font-outline-opacity", "hint-font-outline-opacity", AdvancedValueKind.Decimal, 0, 1),
                Definition("hint.font-shadow-blur-radius", "hint-font-shadow-blur", AdvancedValueKind.Decimal, 0, 1000),
                Definition("hint.font-shadow-color", "hint-font-shadow-color", AdvancedValueKind.Color, 0, 0),
                Definition("hint.font-shadow-opacity", "hint-font-shadow-opacity", AdvancedValueKind.Decimal, 0, 1),
                Definition("hint.font-shadow-stack-count", "hint-font-shadow-stack", AdvancedValueKind.Integer, 1, 100),
                Definition("hint.font-shadow-horizontal-offset", "hint-font-shadow-x", AdvancedValueKind.Decimal, -100, 100),
                Definition("hint.font-shadow-vertical-offset", "hint-font-shadow-y", AdvancedValueKind.Decimal, -100, 100),
                Definition("hint.box-color", "hint-box-color", AdvancedValueKind.Color, 0, 0),
                Definition("hint.box-opacity", "hint-box-opacity", AdvancedValueKind.Decimal, 0, 1),
                Definition("hint.box-border-thickness", "hint-box-border-thickness", AdvancedValueKind.Decimal, 0, 10000),
                Definition("hint.box-border-length", "hint-box-border-length", AdvancedValueKind.Decimal, 0, 10000),
                Definition("hint.box-border-color", "hint-box-border-color", AdvancedValueKind.Color, 0, 0),
                Definition("hint.box-border-opacity", "hint-box-border-opacity", AdvancedValueKind.Decimal, 0, 1),
                Definition("hint.box-border-radius", "hint-box-border-radius", AdvancedValueKind.Decimal, 0, 1000),
                Definition("hint.cell-horizontal-padding", "hint-cell-horizontal-padding", AdvancedValueKind.Decimal, 0, 1000),
                Definition("hint.cell-vertical-padding", "hint-cell-vertical-padding", AdvancedValueKind.Decimal, 0, 1000),
                Definition("hint.background-color", "hint-background-color", AdvancedValueKind.Color, 0, 0),
                Definition("hint.background-opacity", "hint-background-opacity", AdvancedValueKind.Decimal, 0, 1),
                Definition("hint.visible", "hint-visible", AdvancedValueKind.Boolean, 0, 0, "true", "false"),
                Definition("zoom.area-size-source", "zoom-area-source", AdvancedValueKind.Choice, 0, 0, "percent", "last-selected-hint-cell"),
                Definition("zoom.area-width-percent", "zoom-area-width", AdvancedValueKind.Decimal, 0.000001, 100),
                Definition("zoom.area-height-percent", "zoom-area-height", AdvancedValueKind.Decimal, 0.000001, 100),
                Definition("zoom.center", "zoom-center", AdvancedValueKind.Choice, 0, 0, "mouse", "screen-center", "last-selected-hint"),
                Definition("zoom.percent", "zoom-percent", AdvancedValueKind.Decimal, 1, 100),
                Definition("zoom.animation-enabled", "zoom-animation-enabled", AdvancedValueKind.Boolean, 0, 0, "true", "false"),
                Definition("zoom.animation-easing", "zoom-animation-easing", AdvancedValueKind.Text, 0, 0),
                Definition("zoom.animation-duration-millis", "zoom-animation-duration", AdvancedValueKind.Decimal, 0, 10000),
                Definition("indicator.render-as-cursor", "indicator-render-as-cursor", AdvancedValueKind.Boolean, 0, 0, "true", "false"),
                Definition("indicator.enabled", "indicator-enabled", AdvancedValueKind.Boolean, 0, 0, "true", "false")
            };

            string[] decorationSuffixes =
            {
                "max-row-count", "max-column-count", "label-keys", "label-override",
                "box-color", "box-opacity", "box-border-thickness", "box-border-length",
                "box-border-color", "box-border-opacity", "box-border-radius", "closed",
                "font-name", "font-weight", "font-size", "font-color", "font-opacity",
                "font-spacing-percent", "font-vertical-alignment", "font-outline-thickness",
                "font-outline-color", "font-outline-opacity", "font-shadow-blur-radius",
                "font-shadow-color", "font-shadow-opacity", "font-shadow-stack-count",
                "font-shadow-horizontal-offset", "font-shadow-vertical-offset",
                "box-width-percent", "box-height-percent", "cell-horizontal-padding",
                "cell-vertical-padding", "box-shadow-blur-radius", "box-shadow-color",
                "box-shadow-opacity", "box-shadow-stack-count", "box-shadow-horizontal-offset",
                "box-shadow-vertical-offset"
            };
            foreach (string prefix in DecorationPrefixes)
            {
                foreach (string suffix in decorationSuffixes)
                {
                    AdvancedValueKind kind = DecorationKind(suffix);
                    double minimum = DecorationMinimum(suffix);
                    double maximum = DecorationMaximum(suffix);
                    string id = prefix + "-" + suffix.Replace("-", "_");
                    string[] choices = suffix == "font-weight"
                        ? new[]
                        {
                            "thin", "extra-light", "light", "normal", "medium",
                            "demi-bold", "bold", "extra-bold", "black"
                        }
                        : suffix == "font-vertical-alignment"
                            ? new[] { "baseline", "middle" }
                            : suffix == "closed"
                                ? new[] { "true", "false" }
                                : new string[0];
                    result.Add(Definition(
                        "hint." + prefix + "-" + suffix,
                        id,
                        kind,
                        minimum,
                        maximum,
                        choices));
                }
            }
            return result;
        }

        private static AdvancedPropertyDefinition Definition(
            string suffix,
            string id,
            AdvancedValueKind kind,
            double minimum,
            double maximum,
            params string[] choices)
        {
            return new AdvancedPropertyDefinition(suffix, id, kind, minimum, maximum, choices);
        }

        private static AdvancedValueKind DecorationKind(string suffix)
        {
            if (suffix == "closed")
                return AdvancedValueKind.Boolean;
            if (suffix.EndsWith("-color", StringComparison.Ordinal))
                return AdvancedValueKind.Color;
            if (suffix == "font-name")
                return AdvancedValueKind.Text;
            if (suffix == "font-weight" || suffix == "font-vertical-alignment")
                return AdvancedValueKind.Choice;
            if (suffix == "max-row-count" || suffix == "max-column-count" ||
                suffix == "font-shadow-stack-count" || suffix == "box-shadow-stack-count")
                return AdvancedValueKind.Integer;
            if (suffix == "label-keys" || suffix == "label-override")
                return AdvancedValueKind.KeyList;
            return AdvancedValueKind.Decimal;
        }

        private static double DecorationMinimum(string suffix)
        {
            if (suffix == "max-row-count" || suffix == "max-column-count")
                return 1;
            if (suffix == "font-shadow-stack-count" || suffix == "box-shadow-stack-count")
                return 1;
            if (suffix == "font-shadow-horizontal-offset" ||
                suffix == "font-shadow-vertical-offset" ||
                suffix == "box-shadow-horizontal-offset" ||
                suffix == "box-shadow-vertical-offset")
                return -100;
            return 0;
        }

        private static double DecorationMaximum(string suffix)
        {
            if (suffix == "max-row-count" || suffix == "max-column-count")
                return 1000;
            if (suffix == "font-shadow-stack-count" || suffix == "box-shadow-stack-count")
                return 100;
            if (suffix.IndexOf("opacity", StringComparison.OrdinalIgnoreCase) >= 0 ||
                suffix == "font-spacing-percent")
                return 1;
            if (suffix.IndexOf("offset", StringComparison.OrdinalIgnoreCase) >= 0)
                return 100;
            if (suffix.IndexOf("thickness", StringComparison.OrdinalIgnoreCase) >= 0 ||
                suffix.IndexOf("length", StringComparison.OrdinalIgnoreCase) >= 0)
                return 10000;
            if (suffix.IndexOf("radius", StringComparison.OrdinalIgnoreCase) >= 0 ||
                suffix.IndexOf("blur", StringComparison.OrdinalIgnoreCase) >= 0)
                return 1000;
            return 1000;
        }
    }
}
