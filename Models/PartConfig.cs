using System.Collections.Generic;
using System.Linq;

namespace Tower_Builder.Models
{
    public class PartConfig
    {
        public string name { get; set; } = "";
        public Vector3Data position { get; set; } = new();
        public QuaternionData rotation { get; set; } = new();
        public Vector3Data scale { get; set; } = new();
        public ColorData color { get; set; } = new();
        public string material { get; set; } = "";
        public string? group { get; set; }
        public bool cast_shadow { get; set; }
        public bool anchored { get; set; }
        public bool can_collide { get; set; }
        public bool spawn_location { get; set; }
        public bool baseplate { get; set; }
        public bool truss { get; set; }
        public List<TextureEntry> textures { get; set; } = new();

        public PartConfig Clone()
        {
            return new PartConfig
            {
                name = name,
                position = new Vector3Data { x = position.x, y = position.y, z = position.z },
                rotation = new QuaternionData { x = rotation.x, y = rotation.y, z = rotation.z, w = rotation.w },
                scale = new Vector3Data { x = scale.x, y = scale.y, z = scale.z },
                color = new ColorData { r = color.r, g = color.g, b = color.b, a = color.a },
                material = material,
                group = group,
                cast_shadow = cast_shadow,
                anchored = anchored,
                can_collide = can_collide,
                spawn_location = spawn_location,
                baseplate = baseplate,
                truss = truss,
                textures = textures.Select(t => new TextureEntry { face = t.face, kind = t.kind }).ToList()
            };
        }
    }
}
