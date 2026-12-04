using UnityEngine.UI;

namespace Z3.Utils.ExtensionMethods
{
    public static class UiExtensions
    {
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