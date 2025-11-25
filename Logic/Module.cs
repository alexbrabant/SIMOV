using System.Collections.Generic;
using System.Linq;

namespace Logic
{
    public class Module : EducationalElement
    {
        public override string ToString()
        {
            return Name;
        }
        public AvgScore ComputeAverage(IEnumerable<Exam> exams)
        {
            if (exams == null)
                return new AvgScore(0f, this);

            var list = exams.Where(e => e != null && e.Module == this).ToList();
            if (list.Count == 0)
                return new AvgScore(0f, this); 

            float average = list.Average(e => e.Score);
            return new AvgScore(average, this);
        }
    }
}