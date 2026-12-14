using System;

namespace Game.Core.Utilities
{
    // Tính toán kẹp tọa độ Camera 2D trong biên bản đồ (cạnh & góc map), thuần C# để kiểm thử độc lập.
    public static class CameraBoundsMath
    {
        public static (float X, float Y) ClampPosition(
            float targetX,
            float targetY,
            float orthographicSize,
            float aspectRatio,
            float boundsMinX,
            float boundsMinY,
            float boundsMaxX,
            float boundsMaxY
        )
        {
            float halfHeight = Math.Max(0f, orthographicSize);
            float halfWidth = halfHeight * Math.Max(0.01f, aspectRatio);

            float minAllowedX = boundsMinX + halfWidth;
            float maxAllowedX = boundsMaxX - halfWidth;
            float clampedX =
                minAllowedX > maxAllowedX
                    ? (boundsMinX + boundsMaxX) * 0.5f
                    : Math.Clamp(targetX, minAllowedX, maxAllowedX);

            float minAllowedY = boundsMinY + halfHeight;
            float maxAllowedY = boundsMaxY - halfHeight;
            float clampedY =
                minAllowedY > maxAllowedY
                    ? (boundsMinY + boundsMaxY) * 0.5f
                    : Math.Clamp(targetY, minAllowedY, maxAllowedY);

            return (clampedX, clampedY);
        }
    }
}
