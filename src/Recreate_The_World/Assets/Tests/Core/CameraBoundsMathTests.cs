using Game.Core.Utilities;
using NUnit.Framework;

namespace Game.Tests.Core
{
    public sealed class CameraBoundsMathTests
    {
        // OrthoSize = 7, Aspect = 16/9 => halfHeight = 7, halfWidth = 12.4444
        // Bounds: X in [-20, 20], Y in [-12, 12] => allowed X in [-7.5556, 7.5556], allowed Y in [-5, 5]
        private const float OrthoSize = 7f;
        private const float Aspect = 16f / 9f;
        private const float MinX = -20f;
        private const float MaxX = 20f;
        private const float MinY = -12f;
        private const float MaxY = 12f;

        [Test]
        public void ClampPosition_InsideCenter_ReturnsTargetUnchanged()
        {
            (float x, float y) = CameraBoundsMath.ClampPosition(
                2f,
                -3f,
                OrthoSize,
                Aspect,
                MinX,
                MinY,
                MaxX,
                MaxY
            );

            Assert.AreEqual(2f, x, 0.001f);
            Assert.AreEqual(-3f, y, 0.001f);
        }

        [Test]
        public void ClampPosition_AtFourEdges_StopsAtBoundary()
        {
            float expectedMaxX = MaxX - OrthoSize * Aspect;
            float expectedMinX = MinX + OrthoSize * Aspect;
            float expectedMaxY = MaxY - OrthoSize;
            float expectedMinY = MinY + OrthoSize;

            (float leftX, float leftY) = CameraBoundsMath.ClampPosition(
                -19f,
                0f,
                OrthoSize,
                Aspect,
                MinX,
                MinY,
                MaxX,
                MaxY
            );
            Assert.AreEqual(expectedMinX, leftX, 0.001f);
            Assert.AreEqual(0f, leftY, 0.001f);

            (float rightX, _) = CameraBoundsMath.ClampPosition(
                19f,
                0f,
                OrthoSize,
                Aspect,
                MinX,
                MinY,
                MaxX,
                MaxY
            );
            Assert.AreEqual(expectedMaxX, rightX, 0.001f);

            (_, float topY) = CameraBoundsMath.ClampPosition(
                0f,
                11.5f,
                OrthoSize,
                Aspect,
                MinX,
                MinY,
                MaxX,
                MaxY
            );
            Assert.AreEqual(expectedMaxY, topY, 0.001f);

            (_, float bottomY) = CameraBoundsMath.ClampPosition(
                0f,
                -11.5f,
                OrthoSize,
                Aspect,
                MinX,
                MinY,
                MaxX,
                MaxY
            );
            Assert.AreEqual(expectedMinY, bottomY, 0.001f);
        }

        [Test]
        public void ClampPosition_AtAllFourCorners_ClampsBothAxesSimultaneously()
        {
            float expectedMaxX = MaxX - OrthoSize * Aspect;
            float expectedMinX = MinX + OrthoSize * Aspect;
            float expectedMaxY = MaxY - OrthoSize;
            float expectedMinY = MinY + OrthoSize;

            (float tlX, float tlY) = CameraBoundsMath.ClampPosition(
                -19.5f,
                11.8f,
                OrthoSize,
                Aspect,
                MinX,
                MinY,
                MaxX,
                MaxY
            );
            Assert.AreEqual(expectedMinX, tlX, 0.001f);
            Assert.AreEqual(expectedMaxY, tlY, 0.001f);

            (float brX, float brY) = CameraBoundsMath.ClampPosition(
                19.5f,
                -11.8f,
                OrthoSize,
                Aspect,
                MinX,
                MinY,
                MaxX,
                MaxY
            );
            Assert.AreEqual(expectedMaxX, brX, 0.001f);
            Assert.AreEqual(expectedMinY, brY, 0.001f);
        }

        [Test]
        public void ClampPosition_WhenMapSmallerThanViewport_CentersCamera()
        {
            (float x, float y) = CameraBoundsMath.ClampPosition(
                5f,
                5f,
                OrthoSize,
                Aspect,
                -4f,
                -3f,
                6f,
                3f
            );

            Assert.AreEqual(1f, x, 0.001f);
            Assert.AreEqual(0f, y, 0.001f);
        }
    }
}
