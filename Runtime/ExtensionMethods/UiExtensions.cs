using UnityEngine.UI;

namespace Z3.Utils.ExtensionMethods
{
    public static class UiExtensions
    {
        /// <summary> Up when vertical, left when horizontal </summary>
        public static Selectable GetPrevious(this Selectable selectable, Navigation.Mode axis)
        {
            return axis == Navigation.Mode.Horizontal ? selectable.navigation.selectOnLeft : selectable.navigation.selectOnUp;
        }

        /// <summary> Down when vertical, right when horizontal </summary>
        public static Selectable GetNext(this Selectable selectable, Navigation.Mode axis)
        {
            return axis == Navigation.Mode.Horizontal ? selectable.navigation.selectOnRight : selectable.navigation.selectOnDown;
        }

        public static void SetPrevious(this Selectable selectable, Navigation.Mode axis, Selectable previous)
        {
            Navigation navigation = selectable.navigation;
            navigation.mode = Navigation.Mode.Explicit;

            if (axis == Navigation.Mode.Horizontal)
            {
                navigation.selectOnLeft = previous;
            }
            else
            {
                navigation.selectOnUp = previous;
            }

            selectable.navigation = navigation;
        }

        public static void SetNext(this Selectable selectable, Navigation.Mode axis, Selectable next)
        {
            Navigation navigation = selectable.navigation;
            navigation.mode = Navigation.Mode.Explicit;

            if (axis == Navigation.Mode.Horizontal)
            {
                navigation.selectOnRight = next;
            }
            else
            {
                navigation.selectOnDown = next;
            }

            selectable.navigation = navigation;
        }

        /// <summary> Links the neighbors to each other, so explicit navigation skips this selectable </summary>
        public static void SkipNavigation(this Selectable selectable, Navigation.Mode axis)
        {
            Selectable previous = selectable.GetPrevious(axis);
            Selectable next = selectable.GetNext(axis);

            if (previous && previous.GetNext(axis) == selectable)
            {
                previous.SetNext(axis, next);
            }

            if (next && next.GetPrevious(axis) == selectable)
            {
                next.SetPrevious(axis, previous);
            }
        }

        public static void SkipVerticalNavigation(this Selectable selectable)
        {
            selectable.gameObject.SetActive(false);
            Selectable up = selectable.navigation.selectOnUp;
            Selectable down = selectable.navigation.selectOnDown;

            if (up && up.navigation.selectOnDown == selectable)
            {
                Navigation navigation = up.navigation;
                navigation.selectOnDown = down;
                up.navigation = navigation;
            }

            if (down && down.navigation.selectOnUp == selectable)
            {
                Navigation navigation = down.navigation;
                navigation.selectOnUp = up;
                down.navigation = navigation;
            }
        }

        public static void SkipHorizontalNavigation(this Selectable selectable)
        {
            selectable.gameObject.SetActive(false);
            Selectable left = selectable.navigation.selectOnLeft;
            Selectable right = selectable.navigation.selectOnRight;

            if (left && left.navigation.selectOnRight == selectable)
            {
                Navigation navigation = left.navigation;
                navigation.selectOnRight = right;
                left.navigation = navigation;
            }

            if (right && right.navigation.selectOnLeft == selectable)
            {
                Navigation navigation = right.navigation;
                navigation.selectOnLeft = left;
                right.navigation = navigation;
            }
        }
    }
}