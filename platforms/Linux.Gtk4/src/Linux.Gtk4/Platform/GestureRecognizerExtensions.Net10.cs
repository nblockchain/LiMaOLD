#if NET10_0

using System.Runtime.CompilerServices;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Microsoft.Maui.Platforms.Linux.Gtk4.Platform;

internal static class GestureRecognizerExtensionsNet10
{
    [UnsafeAccessor(
        UnsafeAccessorKind.Method,
        Name = "SendTapped")]
    internal static extern void SendTapped(
        this TapGestureRecognizer recognizer,
        View sender,
        Func<IElement?, Point?>? getPosition = null);

    [UnsafeAccessor(
        UnsafeAccessorKind.Method,
        Name = "SendPointerEntered")]
    internal static extern void SendPointerEntered(
        this PointerGestureRecognizer recognizer,
        View sender,
        Func<IElement?, Point?>? getPosition,
        PlatformPointerEventArgs? platformArgs = null,
        ButtonsMask button = ButtonsMask.Primary);

    [UnsafeAccessor(
        UnsafeAccessorKind.Method,
        Name = "SendPointerExited")]
    internal static extern void SendPointerExited(
        this PointerGestureRecognizer recognizer,
        View sender,
        Func<IElement?, Point?>? getPosition,
        PlatformPointerEventArgs? platformArgs = null,
        ButtonsMask button = ButtonsMask.Primary);

    [UnsafeAccessor(
        UnsafeAccessorKind.Method,
        Name = "SendPointerMoved")]
    internal static extern void SendPointerMoved(
        this PointerGestureRecognizer recognizer,
        View sender,
        Func<IElement?, Point?>? getPosition,
        PlatformPointerEventArgs? platformArgs = null,
        ButtonsMask button = ButtonsMask.Primary);

    [UnsafeAccessor(
        UnsafeAccessorKind.Method,
        Name = "SendPointerPressed")]
    internal static extern void SendPointerPressed(
        this PointerGestureRecognizer recognizer,
        View sender,
        Func<IElement?, Point?>? getPosition,
        PlatformPointerEventArgs? platformArgs = null,
        ButtonsMask button = ButtonsMask.Primary);

    [UnsafeAccessor(
        UnsafeAccessorKind.Method,
        Name = "SendPointerReleased")]
    internal static extern void SendPointerReleased(
        this PointerGestureRecognizer recognizer,
        View sender,
        Func<IElement?, Point?>? getPosition,
        PlatformPointerEventArgs? platformArgs = null,
        ButtonsMask button = ButtonsMask.Primary);
}

#endif