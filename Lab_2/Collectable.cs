using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Lab_2
{
    public abstract class Collectable
    {
        protected System.Windows.Point position;
        protected Size size;
        protected double lifetime;
        protected Ellipse sprite;

        public Collectable(System.Windows.Point position, double size, double lifetime)
        {
            this.position = position;
            this.size = new Size(size, size);
            this.lifetime = lifetime;

            sprite = new Ellipse();
            sprite.StrokeThickness = 2;
            sprite.Stroke = Brushes.Black;
            sprite.HorizontalAlignment = HorizontalAlignment.Center;
            sprite.VerticalAlignment = VerticalAlignment.Center;
            sprite.Width = this.size.Width;
            sprite.Height = this.size.Height;
            sprite.RenderTransform = new TranslateTransform(position.X, position.Y);
        }

        public bool isMouseOnObject(System.Windows.Point mousePosition)
        {
            try
            {
                // Получаем текущую позицию сферы на Canvas
                var transform = sprite.RenderTransform as TranslateTransform;
                if (transform == null) return false;

                double centerX = transform.X + size.Width / 2;
                double centerY = transform.Y + size.Height / 2;
                double radius = size.Width / 2;

                double distanceX = mousePosition.X - centerX;
                double distanceY = mousePosition.Y - centerY;
                double distance = Math.Sqrt(distanceX * distanceX + distanceY * distanceY);

                bool result = distance <= radius;

                

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in isMouseOnObject: {ex.Message}");
                return false;
            }
        }

        public Ellipse getSprite()
        {
            return sprite;
        }

        public bool updateLifetime(double delta)
        {
            lifetime -= delta;
            return lifetime <= 0;
        }
        public virtual bool IsAvailable(Player player)
        {
            return true; // По умолчанию сфера всегда доступна
        }
        public abstract bool onClick(Player player, IEnemy currentEnemy, System.Windows.Point mousePosition);
    }
}