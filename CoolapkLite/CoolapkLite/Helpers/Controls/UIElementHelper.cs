using CoolapkLite.Common;
using System;
using System.ComponentModel;
using Windows.Foundation.Metadata;
using Windows.System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Input;

namespace CoolapkLite.Helpers
{
    public static class UIElementHelper
    {
        #region ContextFlyout

        /// <summary>
        /// Identifies the ContextFlyout dependency property.
        /// </summary>
        public static readonly DependencyProperty ContextFlyoutProperty =
            DependencyProperty.RegisterAttached(
                "ContextFlyout",
                typeof(FlyoutBase),
                typeof(UIElementHelper),
                new PropertyMetadata(null, OnContextFlyoutChanged));

        /// <summary>
        /// Gets the flyout associated with this element.
        /// </summary>
        /// <param name="element">The element from which the property value is read.</param>
        /// <returns>The flyout associated with this element, if any; otherwise, <see langword="null"/>. The default is <see langword="null"/>.</returns>
        public static FlyoutBase GetContextFlyout(this UIElement element)
        {
            return (FlyoutBase)element.GetValue(ContextFlyoutProperty);
        }

        /// <summary>
        /// Sets the flyout associated with this element.
        /// </summary>
        /// <param name="element">The element on which to set the attached property.</param>
        /// <param name="value">The flyout associated with this element.</param>
        public static void SetContextFlyout(this UIElement element, FlyoutBase value)
        {
            element.SetValue(ContextFlyoutProperty, value);
        }

        private static void OnContextFlyoutChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is UIElement element)) { return; }
            if (ApiInfoHelper.IsContextFlyoutSupported)
            {
                element.ContextFlyout = e.NewValue as FlyoutBase;
            }
            else if (element is FrameworkElement frameworkElement)
            {
                FlyoutBase.SetAttachedFlyout(frameworkElement, e.NewValue as FlyoutBase);

                element.KeyDown -= OnKeyDown;
                element.Holding -= OnHolding;
                element.RightTapped -= OnRightTapped;

                if (element != null)
                {
                    element.KeyDown += OnKeyDown;
                    element.Holding += OnHolding;
                    element.RightTapped += OnRightTapped;
                }
            }
        }

        private static void OnKeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e?.Handled == true) { return; }
            if (e.Key == VirtualKey.Menu)
            {
                FlyoutBase.ShowAttachedFlyout(sender as FrameworkElement);
                if (e != null) { e.Handled = true; }
            }
        }

        private static void OnHolding(object sender, HoldingRoutedEventArgs e)
        {
            if (e?.Handled == true || !(sender is FrameworkElement element)) { return; }
            FlyoutBase flyout = FlyoutBase.GetAttachedFlyout(element);
            if (flyout is MenuFlyout menu)
            {
                menu.ShowAt(element, e.GetPosition(element));
            }
            else
            {
                FlyoutBase.ShowAttachedFlyout(sender as FrameworkElement);
            }
            if (e != null) { e.Handled = true; }
        }

        private static void OnRightTapped(object sender, RightTappedRoutedEventArgs e)
        {
            if (e?.Handled == true || !(sender is FrameworkElement element)) { return; }
            FlyoutBase flyout = FlyoutBase.GetAttachedFlyout(element);
            if (flyout is MenuFlyout menu)
            {
                menu.ShowAt(element, e.GetPosition(element));
            }
            else
            {
                FlyoutBase.ShowAttachedFlyout(sender as FrameworkElement);
            }
            if (e != null) { e.Handled = true; }
        }

        #endregion

        #region CornerRadius

        /// <summary>
        /// Identifies the CornerRadius dependency property.
        /// </summary>
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(UIElementHelper),
                new PropertyMetadata(null, OnCornerRadiusChanged));

        /// <summary>
        /// Gets the radius for the corners of the control's border.
        /// </summary>
        /// <param name="element">The element from which the property value is read.</param>
        /// <returns>The degree to which the corners are rounded, expressed as values of the CornerRadius structure.</returns>
        public static CornerRadius GetCornerRadius(this Control element)
        {
            return (CornerRadius)element.GetValue(CornerRadiusProperty);
        }

        /// <summary>
        /// Sets the radius for the corners of the control's border.
        /// </summary>
        /// <param name="element">The element on which to set the attached property.</param>
        /// <param name="value">The flyout associated with this element.</param>
        public static void SetCornerRadius(this Control element, CornerRadius value)
        {
            element.SetValue(CornerRadiusProperty, value);
        }

        private static void OnCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is Control element)) { return; }
            if (ApiInfoHelper.IsCornerRadiusSupported)
            {
                element.CornerRadius = element.GetCornerRadius();
            }
        }

        #endregion

        #region AllowFocusOnInteraction

        /// <summary>
        /// Identifies the AllowFocusOnInteraction dependency property.
        /// </summary>
        public static readonly DependencyProperty AllowFocusOnInteractionProperty =
            DependencyProperty.RegisterAttached(
                "AllowFocusOnInteraction",
                typeof(bool),
                typeof(UIElementHelper),
                new PropertyMetadata(false, OnAllowFocusOnInteractionChanged));

        /// <summary>
        /// Gets a value that indicates whether the element automatically gets focus when the user interacts with it.
        /// </summary>
        /// <param name="element">The element from which the property value is read.</param>
        /// <returns>A value that indicates whether the element automatically gets focus when the user interacts with it.</returns>
        public static bool GetAllowFocusOnInteraction(this FrameworkElement element)
        {
            return (bool)element.GetValue(AllowFocusOnInteractionProperty);
        }

        /// <summary>
        /// Sets a value that indicates whether the element automatically gets focus when the user interacts with it.
        /// </summary>
        /// <param name="element">The element on which to set the attached property.</param>
        /// <param name="value">A value that indicates whether the element automatically gets focus when the user interacts with it.</param>
        public static void SetAllowFocusOnInteraction(this FrameworkElement element, bool value)
        {
            element.SetValue(AllowFocusOnInteractionProperty, value);
        }

        private static void OnAllowFocusOnInteractionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is FrameworkElement element)) { return; }
            if (ApiInformation.IsPropertyPresent("Windows.UI.Xaml.FrameworkElement", "AllowFocusOnInteraction"))
            {
                element.AllowFocusOnInteraction = e.NewValue is true;
            }
        }

        #endregion

        #region CanContentRenderOutsideBounds

        /// <summary>
        /// Identifies the CanContentRenderOutsideBounds dependency property.
        /// </summary>
        public static readonly DependencyProperty CanContentRenderOutsideBoundsProperty =
            DependencyProperty.RegisterAttached(
                "CanContentRenderOutsideBounds",
                typeof(bool),
                typeof(UIElementHelper),
                new PropertyMetadata(false, OnCanContentRenderOutsideBoundsChanged));

        /// <summary>
        /// Gets the value of the CanContentRenderOutsideBounds dependency property <see cref="ScrollViewer.CanContentRenderOutsideBounds"/> XAML attached property on a specified element.
        /// </summary>
        /// <param name="element">The element from which the property value is read.</param>
        /// <returns>
        /// The value of the property, as obtained from the property store.
        /// </returns>
        public static bool GetCanContentRenderOutsideBounds(this DependencyObject element)
        {
            return (bool)element.GetValue(CanContentRenderOutsideBoundsProperty);
        }

        /// <summary>
        /// Sets the value of the CanContentRenderOutsideBounds dependency property <see cref="ScrollViewer.CanContentRenderOutsideBounds"/> XAML attached property on a specified element.
        /// </summary>
        /// <param name="element">The element on which to set the property value.</param>
        /// <param name="value">The value to set.</param>
        public static void SetCanContentRenderOutsideBounds(this DependencyObject element, bool value)
        {
            element.SetValue(CanContentRenderOutsideBoundsProperty, value);
        }

        private static void OnCanContentRenderOutsideBoundsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ScrollContentPresenter ScrollContentPresenter)
            {
                if (ApiInformation.IsPropertyPresent("Windows.UI.Xaml.Controls.ScrollContentPresenter", "CanContentRenderOutsideBounds"))
                {
                    ScrollContentPresenter.CanContentRenderOutsideBounds = e.NewValue is true;
                }
            }
            else if (d is DependencyObject element)
            {
                if (ApiInformation.IsPropertyPresent("Windows.UI.Xaml.Controls.ScrollViewer", "CanContentRenderOutsideBoundsProperty"))
                {
                    element.SetValue(ScrollViewer.CanContentRenderOutsideBoundsProperty, e.NewValue is true);
                }
            }
        }

        #endregion

        #region BackgroundTransition

        /// <summary>
        /// Identifies the BackgroundTransition dependency property.
        /// </summary>
        public static readonly DependencyProperty BackgroundTransitionProperty =
            DependencyProperty.RegisterAttached(
                "BackgroundTransition",
                typeof(bool),
                typeof(UIElementHelper),
                new PropertyMetadata(false, OnBackgroundTransitionChanged));

        /// <summary>
        /// Gets an instance of BrushTransition to automatically animate changes to the Background property.
        /// </summary>
        /// <param name="element">The element from which to read the property value.</param>
        /// <returns>An instance of BrushTransition to automatically animate changes to the Background; otherwise, <see langword="null"/>. The default is <see langword="null"/>.</returns>
        public static bool GetBackgroundTransition(this UIElement element)
        {
            return (bool)element.GetValue(BackgroundTransitionProperty);
        }

        /// <summary>
        /// Sets an instance of BrushTransition to automatically animate changes to the Background property.
        /// </summary>
        /// <param name="element">The element on which to set the attached property.</param>
        /// <param name="value">The instance of BrushTransition to automatically animate changes to the Background property.</param>
        public static void SetBackgroundTransition(this UIElement element, bool value)
        {
            element.SetValue(BackgroundTransitionProperty, value);
        }

        private static void OnBackgroundTransitionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (ApiInformation.IsTypePresent("Windows.UI.Xaml.BrushTransition"))
            {
                switch (d)
                {
                    case Panel panel:
                        panel.BackgroundTransition = e.NewValue is true ? new BrushTransition() : null;
                        break;
                    case Border border:
                        border.BackgroundTransition = e.NewValue is true ? new BrushTransition() : null;
                        break;
                    case ContentPresenter contentPresenter:
                        contentPresenter.BackgroundTransition = e.NewValue is true ? new BrushTransition() : null;
                        break;
                }
            }
        }

        #endregion

        /// <summary>
        /// Returns an awaitable object that waits for the <see cref="FrameworkElement.Loaded"/> event.
        /// </summary>
        /// <typeparam name="TSource">The type of the source element to wait for.</typeparam>
        /// <param name="element">The <see cref="FrameworkElement"/> to wait for.</param>
        /// <returns>An awaitable object that completes when the element is loaded.</returns>
        public static ElementLoadedSwitcher<TSource, DependencyObject> ResumeOnLoadedAsync<TSource>(this TSource element) where TSource : FrameworkElement => new ElementLoadedSwitcher<TSource, DependencyObject>(element);

        /// <summary>
        /// Returns an awaitable object that waits for the <see cref="FrameworkElement.Loaded"/> event and retrieves the target control using the specified <paramref name="predicate"/>.
        /// </summary>
        /// <typeparam name="TSource">The type of the source element to wait for.</typeparam>
        /// <typeparam name="TResult">The type of the target control.</typeparam>
        /// <param name="element">The <see cref="FrameworkElement"/> to wait for.</param>
        /// <param name="predicate">A function that retrieves the target control after loading. Also serves as a fallback completion check when <see cref="FrameworkElement.IsLoaded"/> is not supported. Can be <see langword="null"/>.</param>
        /// <returns>An awaitable object that returns the target control, or <see langword="null"/> if the <paramref name="predicate"/> is <see langword="null"/> or does not find the control.</returns>
        public static ElementLoadedSwitcher<TSource, TResult> ResumeOnLoadedAsync<TSource, TResult>(this TSource element, Func<TSource, TResult> predicate) where TSource : FrameworkElement where TResult : DependencyObject => new ElementLoadedSwitcher<TSource, TResult>(element, predicate);
    }

    /// <summary>
    /// A helper type that waits for the <see cref="FrameworkElement.Loaded"/> event and retrieves the target control using the specified predicate. This type is not intended to be used directly from your code.
    /// </summary>
    /// <typeparam name="TSource">The type of the source element to wait for.</typeparam>
    /// <typeparam name="TResult">The type of the target control.</typeparam>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public class ElementLoadedSwitcher<TSource, TResult> : IThreadSwitcher<ElementLoadedSwitcher<TSource, TResult>> where TSource : FrameworkElement where TResult : DependencyObject
    {
        private readonly TSource element;
        private readonly Func<TSource, TResult> predicate;
        private TResult result;

        /// <summary>
        /// Initializes a new instance of the <see cref="ElementLoadedSwitcher{TSource, TResult}"/> class.
        /// </summary>
        /// <param name="element">The element whose <see cref="FrameworkElement.Loaded"/> event to await.</param>
        /// <param name="predicate">A function used to retrieve the target control after loading. Also serves as a fallback completion check when <see cref="FrameworkElement.IsLoaded"/> is unsupported. May be <see langword="null"/>.</param>
        public ElementLoadedSwitcher(TSource element, Func<TSource, TResult> predicate = null)
        {
            this.element = element;
            this.predicate = predicate;
            result = null;
        }

        /// <inheritdoc/>
        public bool IsCompleted
        {
            get
            {
                if (ApiInfoHelper.IsFrameworkElementIsLoadedSupported)
                {
                    if (element.IsLoaded)
                    {
                        result = predicate?.Invoke(element);
                        return true;
                    }
                    return false;
                }
                return (result = predicate?.Invoke(element)) != null;
            }
        }

        /// <inheritdoc/>
        public TResult GetResult() => result;

        /// <inheritdoc/>
        void IThreadSwitcher.GetResult() => GetResult();

        /// <inheritdoc/>
        public ElementLoadedSwitcher<TSource, TResult> GetAwaiter() => this;

        /// <inheritdoc/>
        IThreadSwitcher IThreadSwitcher.GetAwaiter() => this;

        /// <inheritdoc/>
        public void OnCompleted(Action continuation)
        {
            TSource element = this.element;
            element.Loaded -= OnLoaded;
            element.Loaded += OnLoaded;
            void OnLoaded(object sender, RoutedEventArgs e)
            {
                element.Loaded -= OnLoaded;
                result = predicate?.Invoke(element);
                continuation();
            }
        }
    }
}
