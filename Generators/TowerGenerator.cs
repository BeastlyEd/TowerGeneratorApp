using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Tower_Builder.Models;

namespace Tower_Builder.Generators
{
    public class TowerGenerator : IGenerator
    {
        // CONFIG
        public ColorData BaseColor = new ColorData { r = 0.0f, g = 0.3f, b = 0.85f, a = 1.0f }; 
        public ColorData TopColor = new ColorData { r = 0.0f, g = 0.2f, b = 0.3f, a = 1.0f }; 
        public int Floors = 10; 
        public float WallWidth = 100.0f;
        public bool IsFrontTransparent = true;
        public float WallHeight = 10.0f;


        public string GenerateJson()
        {
            List<PartConfig> partsList = CreateTower();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true, // Set to false if you want each object on a single line
                Converters = { new ExplicitFloatConverter()}
            };

            // Serialize each part individually into a list of strings
            var jsonObjects = partsList
                .Select(part => JsonSerializer.Serialize(part, options));

            // Join them by commas (or Environment.NewLine for NDJSON)
            return string.Join(",\n", jsonObjects);
        }



        private PartConfig createPart(ColorData color, Vector3Data position, Vector3Data scale, QuaternionData rotation)
        {
            return new PartConfig
            {
                name = "TowerWall_Piece",
                position = position,
                rotation = rotation,
                scale = scale,
                color = color,
                material = "Plastic",
                group = null,
                cast_shadow = false,
                anchored = true,
                can_collide = true,
                spawn_location = false,
                baseplate = false,
                truss = false,
                textures = new List<TextureEntry>
                {
                }
            };
        }

        
        float Lerp(float a, float b, float t) 
        {
            return a + (b - a) * t;
        }

        private List<PartConfig> CreateTower()
        {
            List<PartConfig> parts = new List<PartConfig>();

            // CREATE BORDERS
            float halfSize = WallWidth / 2.0f;


            ColorData borderColor = new ColorData { r = 1, g = 1, b = 1, a = 0 };
            
            float towerMiddle = (Floors / 2) * WallHeight;


            parts.Add(createPart(
                    borderColor,
                    new Vector3Data { x = 0.0f, y = towerMiddle, z = halfSize },
                    new Vector3Data { x = WallWidth + 1.0f, y = WallHeight * Floors, z = 1.2f },
                    new QuaternionData { x = 0.0f, y = 0.0f, z = 0.0f, w = 1.0f }
                )); 
                

                // Back Wall
                parts.Add(createPart(
                    borderColor,
                    new Vector3Data { x = 0.0f, y = towerMiddle, z = -halfSize },
                    new Vector3Data { x = WallWidth + 1.0f, y = WallHeight * Floors, z = 1.2f },
                    new QuaternionData { x = 0.0f, y = 0.0f, z = 0.0f, w = 1.0f }
                ));

                // Left Wall
                parts.Add(createPart(
                    borderColor,
                    new Vector3Data { x = -halfSize, y = towerMiddle, z = 0.0f },
                    new Vector3Data { x = 1.2f, y = WallHeight * Floors, z = WallWidth + 1.0f },
                    new QuaternionData { x = 0.0f, y = 0.0f, z = 0.0f, w = 1.0f }
                ));

                // Right Wall
                parts.Add(createPart(
                    borderColor,
                    new Vector3Data { x = halfSize, y = towerMiddle, z = 0.0f },
                    new Vector3Data { x = 1.2f, y = WallHeight, z = WallWidth + 1.0f },
                    new QuaternionData { x = 0.0f, y = 0.0f, z = 0.0f, w = 1.0f }
                ));


            for (int i = 1; i <= Floors; i++)
            {
                float t = (Floors > 1) ? (float)(i - 1) / (Floors - 1) : 0.0f;

                ColorData floorColor = new ColorData
                {
                    r = Lerp(BaseColor.r, TopColor.r, t),
                    g = Lerp(BaseColor.g, TopColor.g, t),
                    b = Lerp(BaseColor.b, TopColor.b, t),
                    a = Lerp(BaseColor.a, TopColor.a, t)
                };
                
                ColorData FrontFloorColor = new ColorData
                {
                    r = Lerp(BaseColor.r, TopColor.r, t),
                    g = Lerp(BaseColor.g, TopColor.g, t),
                    b = Lerp(BaseColor.b, TopColor.b, t),
                    a = Lerp(BaseColor.a, TopColor.a, t) / 2
                };

                float currentY = (WallHeight / 2.0f) + (WallHeight * (i - 1));

                // Front Wall


                parts.Add(createPart(
                    IsFrontTransparent? FrontFloorColor : floorColor,
                    new Vector3Data { x = 0.0f, y = currentY, z = halfSize },
                    new Vector3Data { x = WallWidth + 1.0f, y = WallHeight, z = 1.0f },
                    new QuaternionData { x = 0.0f, y = 0.0f, z = 0.0f, w = 1.0f }
                )); 
                

                // Back Wall
                parts.Add(createPart(
                    floorColor,
                    new Vector3Data { x = 0.0f, y = currentY, z = -halfSize },
                    new Vector3Data { x = WallWidth + 1.0f, y = WallHeight, z = 1.0f },
                    new QuaternionData { x = 0.0f, y = 0.0f, z = 0.0f, w = 1.0f }
                ));

                // Left Wall
                parts.Add(createPart(
                    floorColor,
                    new Vector3Data { x = -halfSize, y = currentY, z = 0.0f },
                    new Vector3Data { x = 1.0f, y = WallHeight, z = WallWidth + 1.0f },
                    new QuaternionData { x = 0.0f, y = 0.0f, z = 0.0f, w = 1.0f }
                ));

                // Right Wall
                parts.Add(createPart(
                    floorColor,
                    new Vector3Data { x = halfSize, y = currentY, z = 0.0f },
                    new Vector3Data { x = 1.0f, y = WallHeight, z = WallWidth + 1.0f },
                    new QuaternionData { x = 0.0f, y = 0.0f, z = 0.0f, w = 1.0f }
                ));
            }

            return parts;
        }
    }
}