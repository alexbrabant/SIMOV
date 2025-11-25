using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Logic
{
    [DataContract]
    public class Unit : EducationalElement
    {
        [DataMember] private List<ModUnit> modUnits = new List<ModUnit>();
        public ModUnit[] ListModUnits()
        {
            return modUnits.ToArray();
        }
        public void AddModUnit(ModUnit r)
        {
            modUnits.Add(r);
        }
        public void RemoveModUnit(ModUnit r)
        {
            modUnits.Remove(r);
        }        
        public AvgScore[] ComputeAverages(IEnumerable<Exam> exams)
        {
            List<AvgScore> avgScores = new List<AvgScore>();
            foreach (ModUnit mu in modUnits)
            {
                if (mu == null || mu.Module == null)
                    continue; 

                AvgScore avg = mu.Module.ComputeAverage(exams);
                avgScores.Add(avg);
            }
            return avgScores.ToArray();
        }
    }
}
