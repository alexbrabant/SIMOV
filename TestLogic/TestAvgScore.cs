using Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestLogic
{
    public class TestAvgScore
    {
        [Fact]
        public void TestName()
        {
            Module m = new Module() { Name = "Test", Coef = 2 };
            AvgScore avg = new AvgScore(10, m);
            Assert.Equal("Test", avg.Element.Name);
            Assert.Equal(10, (double)avg.Average, 3);
        }
        [Fact]
        public void TestComputeUnit()
        {
            Module m1 = new Module() { Name = "M1", Coef = 2 };
            Module m2 = new Module() { Name = "M2", Coef = 1 };
            Module m3 = new Module() { Name = "M3", Coef = 1 };
            Unit u = new Unit() { Name = "U1" };

            ModUnit mu1 = new ModUnit();
            mu1.Module = m1;
            mu1.Unit = u;
            mu1.Coef = 2;
            u.AddModUnit(mu1);

            ModUnit mu2 = new ModUnit();
            mu2.Module = m2;
            mu2.Unit = u;
            mu2.Coef = 1;
            u.AddModUnit(mu2);

            ModUnit mu3 = new ModUnit();
            mu3.Module = m3;
            mu3.Unit = u;
            mu3.Coef = 1;
            u.AddModUnit(mu3);

            List<Exam> exams = new List<Exam>()
            {
                new Exam() { Module = m1, Score = 10 },
                new Exam() { Module = m1, Score = 14 },
                new Exam() { Module = m2, Score = 8 }
            };

            AvgScore[] results = u.ComputeAverages(exams);

            Assert.Equal(3, results.Length); 

            var avgM1 = results.First(a => a.Element == m1);
            Assert.Equal(12f, avgM1.Average, 3f);

            var avgM2 = results.First(a => a.Element == m2);
            Assert.Equal(8f, avgM2.Average, 3f);

            var avgM3 = results.First(a => a.Element == m3);
            Assert.Equal(0f, avgM3.Average, 3f);

        }
    }
}
