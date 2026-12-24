using System;
using UnityEngine;

[Serializable]
public struct MagicAnimSettings
{
	[Tooltip("Пауза перед началом покачивания")]
	public float pauseBefore;

	[Tooltip("Угол покачивания в градусах (Y)")]
	public float swingAngleDeg;

	[Tooltip("Длительность каждого шага покачивания")]
	public float stepDuration;

	[Tooltip("Функция интерполяции для каждого шага")]
	public MagicEasingType easing;
}
