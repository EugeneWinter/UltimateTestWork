namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator1
    {
        private List<(double x, double y)> points;

        public TW12Calculator1(int numberOfPoints)
        {
            points = GenerateRandomPoints(numberOfPoints);
        }

        private List<(double x, double y)> GenerateRandomPoints(int count)
        {
            Random random = new Random();
            List<(double x, double y)> points = new List<(double x, double y)>();
            for (int i = 0; i < count; i++)
            {
                points.Add((random.NextDouble() * 100, random.NextDouble() * 100));
            }
            return points;
        }

        public string GetOriginalPoints()
        {
            return string.Join(Environment.NewLine, points.Select(p => $"({p.x:F2}, {p.y:F2})"));
        }

        public string CalculateA()
        {
            if (points.Count < 2)
            {
                return "Необходимо больше одной точки для определения окружности.";
            }

            double bestX = 0, bestY = 0, bestRadius = 0;
            int maxPointsOnCircle = 0;

            for (int i = 0; i < points.Count; i++)
            {
                for (int j = i + 1; j < points.Count; j++)
                {
                    double centerX = (points[i].x + points[j].x) / 2;
                    double centerY = (points[i].y + points[j].y) / 2;
                    double radius = Math.Sqrt(Math.Pow(points[i].x - points[j].x, 2) + Math.Pow(points[i].y - points[j].y, 2)) / 2;

                    int pointsOnCircle = 0;
                    foreach (var point in points)
                    {
                        double distance = Math.Sqrt(Math.Pow(point.x - centerX, 2) + Math.Pow(point.y - centerY, 2));
                        if (Math.Abs(distance - radius) < 1e-6)
                        {
                            pointsOnCircle++;
                        }
                    }

                    if (pointsOnCircle > maxPointsOnCircle)
                    {
                        maxPointsOnCircle = pointsOnCircle;
                        bestX = centerX;
                        bestY = centerY;
                        bestRadius = radius;
                    }
                }
            }

            return $"Центр окружности: ({bestX:F2}, {bestY:F2}), Радиус: {bestRadius:F2}, Количество точек: {maxPointsOnCircle}";
        }
    }
}