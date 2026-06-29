namespace CG_BTBuoi12
{
    public class Student
    {
        public static int count = 0;
        private int age;
        public string Name;
        public float Math;
        public float Physics;
        public float Chemistry;
        private string rank;

        public Student()
        {
            count++;
        }

        public Student(string name, float math, float physics, float chemistry)
        {
            count++;

            Name = name;
            Math = math;
            Physics = physics;
            Chemistry = chemistry;
        }

        // Bai 5: Property
        public int Age
        {
            get { return age; }
            set
            {
                if (value >= 0 && value <= 120) age = value;
            }
        }

        public float Average()
        {
            return (Math + Physics + Chemistry) / 3;
        }

        public void Rank()
        {
            if (Average() >= 8)
            {
                rank = "Gioi";
            }
            else if (Average() >= 6.5)
            {
                rank = "Kha"; 
            }
            else if (Average() >= 5)
            {
                rank = "Trung Binh";
            }
            else
            {
                rank = "Yeu";
            }
        }

        public void Display()
        {
            Console.WriteLine($"Xep loai cua hoc sinh {Name}: {rank}");
        }
    }
}
