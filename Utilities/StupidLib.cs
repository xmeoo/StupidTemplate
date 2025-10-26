using System;
using System.Collections.Generic;
using System.Text;

namespace StupidTemplate.Utilities
{
    internal class StupidLib
    {
        public static bool A => ControllerInputPoller.instance.rightControllerPrimaryButton;
        public static bool B => ControllerInputPoller.instance.rightControllerSecondaryButton;
        public static bool X => ControllerInputPoller.instance.leftControllerPrimaryButton;
        public static bool Y => ControllerInputPoller.instance.leftControllerSecondaryButton;
        public static bool RT => ControllerInputPoller.instance.rightControllerIndexFloat > 0.1;
        public static bool RG => ControllerInputPoller.instance.rightControllerGripFloat > 0.1;
        public static bool LT => ControllerInputPoller.instance.leftControllerIndexFloat > 0.1;
        public static bool LG => ControllerInputPoller.instance.leftControllerGripFloat > 0.1;
        public static bool RTR => ControllerInputPoller.instance.rightControllerIndexFloat < 0.1;
        public static bool RGR => ControllerInputPoller.instance.rightControllerGripFloat < 0.1;
        public static bool LTR => ControllerInputPoller.instance.leftControllerIndexFloat < 0.1;
        public static bool LGR => ControllerInputPoller.instance.leftControllerGripFloat < 0.1;
    }
}
