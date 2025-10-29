using SocialLink.Core.Application.Dto.Coordinate;
using SocialLink.Core.Application.Enums;
using SocialLink.Core.Domain.Enums;

namespace SocialLink.Core.Application.Extensions
{
    public static class CoordinateDtoExtension
    {
        public static List<CoordinateDto> TransformBySizeAndOrientation(this CoordinateDto dto, ShipType shipType, ShipOrientation orientation)
        {
            List<CoordinateDto> result = new List<CoordinateDto>();
            int shipSize = (int)shipType;

            for (int i = 0; i < shipSize; i++)
            {
                int axisX = orientation switch
                {
                    ShipOrientation.LEFT => dto.X - i,
                    ShipOrientation.RIGHT => dto.X + i,
                    _ => dto.X
                };

                int axisY = orientation switch
                {
                    ShipOrientation.UP => dto.Y - i,
                    ShipOrientation.DOWN => dto.Y + i,
                    _ => dto.Y
                };

                result.Add(new CoordinateDto { X = axisX, Y = axisY });
            }

            return result;
        }
    }
}
