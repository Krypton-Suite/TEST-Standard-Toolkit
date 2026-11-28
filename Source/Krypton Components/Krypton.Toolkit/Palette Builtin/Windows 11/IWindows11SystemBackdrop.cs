#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege et al. 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Windows 11 system backdrop applied to a <see cref="KryptonForm"/> when the resolved palette implements <see cref="IWindows11SystemBackdrop"/>.
/// </summary>
/// <remarks>
/// Values match <c>DWM_SYSTEMBACKDROP_TYPE</c>. Mica and Acrylic require Windows 11 22H2.
/// On earlier Windows, Acrylic falls back to the Windows 10 acrylic accent policy and Mica keeps a solid fill.
/// </remarks>
public enum Windows11BackdropKind
{
    /// <summary>No system backdrop (<c>DWMSBT_NONE</c>).</summary>
    None = 1,

    /// <summary>Mica (<c>DWMSBT_MAINWINDOW</c>).</summary>
    Mica = 2,

    /// <summary>Acrylic (<c>DWMSBT_TRANSIENTWINDOW</c>).</summary>
    Acrylic = 3
}

/// <summary>
/// Marks a palette that hosts the Windows 11 Mica or Acrylic material on <see cref="KryptonForm"/>.
/// </summary>
/// <remarks>
/// Only the form client is punched through to DWM. Caption chrome and child controls stay opaque.
/// </remarks>
public interface IWindows11SystemBackdrop
{
    /// <summary>Gets the DWM backdrop kind for this palette.</summary>
    Windows11BackdropKind BackdropKind { get; }

    /// <summary>
    /// Gets a value indicating whether DWM should use immersive dark mode for the material.
    /// </summary>
    bool UseImmersiveDarkMode { get; }
}
