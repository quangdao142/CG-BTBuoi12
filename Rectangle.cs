namespace CG_BTBuoi12
{
    public class Rectangle
    {
        public int Width = 10;
        public int Height = 15;

        public int Area()
        {
            return this.Width * this.Height;
        }

        public int Perimeter()
        {
            return (this.Width + this.Height) * 2;
        }
    }
}
