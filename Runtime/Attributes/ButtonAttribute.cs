using System;
using JetBrains.Annotations;
using UnityEngine;

namespace OpusGrade.DailyCarry.Editors.Attributes {

    /// <summary>
    /// Marks a method to display as a button in the inspector.
    /// </summary>
    [UsedImplicitly]
    [AttributeUsage(AttributeTargets.Method)]
    public class ButtonAttribute : PropertyAttribute {

        public readonly string label;

        public ButtonAttribute(string label = null) => this.label = label;

    }

}