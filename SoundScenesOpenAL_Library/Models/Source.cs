using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace SoundScenesOpenAL_Library.Models
{
 

    public class Source
    {
        public Source()
        {
        }

        public string Name { get; set; }
        public string SoundFilePath { get; set; }
     //   public Vector3 StartPosition { get; set; } // [x, y, z]
     //   public Vector3 Velocity { get; set; } // [x, y, z]
        public List<MovementPoint> Path { get; set; } = new(); // lista punktów z prędkościami
 
        public float Gain { get; set; } = 1.0f; // Głośność źródła dźwięku 1.0 = 100%

        public float Pitch { get; set; } = 1.0f; // Wysokość dźwięku 1.0 = normalna wysokość

        // Odległość odniesienia w metrach (AL_REFERENCE_DISTANCE): bliżej niż ta odległość głośność już nie rośnie,
        // dalej maleje jak ReferenceDistance / odległość. 1.0 = wartość domyślna OpenAL; 0 = brak tłumienia z odległością.
        public float ReferenceDistance { get; set; } = 1.0f;


        public bool Loop { get; set; } = false;

       // public Source(string name, string soundFilePath, Vector3 startPosition, Vector3 velocity, List<MovementPoint> path, float gain, float pitch, bool loop)
        public Source(string name, string soundFilePath,   List<MovementPoint> path, float gain, float pitch, bool loop)
        {
            Name = name;
            SoundFilePath = soundFilePath;
         //   StartPosition = startPosition;
          //  Velocity = velocity;
            Path = path;
            Gain = gain;
            Pitch = pitch;
            Loop = loop;
        }

        public Vector3 GetStartPosition() => Path != null && Path.Count > 0 ? Path[0].Position : Vector3.Zero;
     }
}
