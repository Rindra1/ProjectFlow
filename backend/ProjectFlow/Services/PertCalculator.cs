using ProjectFlow.Interfaces;
using ProjectFlow.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProjectFlow.Services;

public class PertCalculator : IPertCalculator
{
    public List<PertTask> CalculateEarliestDates(List<PertTask> tasks)
    {
        int test = 0;
        List<PertTask> liste = new List<PertTask>();
        List<PertTask> tmp = new List<PertTask>();
        int num = test;
        if (num != 0)
        {
            if (num != 1)
            {
                goto IL_0389;
            }
        }
        else
        {
            List<PertTask> debut = tasks.Where((PertTask x) => x.Predecessor == "début").ToList();
            foreach (PertTask d in debut)
            {
                liste.Add(new PertTask
                {
                    TaskId = d.TaskId,
                    Duration = d.Duration,
                    Predecessor = d.Predecessor,
                    TaskName = d.TaskName
                });
                tmp.Add(new PertTask
                {
                    TaskId = d.TaskId,
                    Duration = d.Duration,
                    Predecessor = d.Predecessor,
                    TaskName = d.TaskName
                });
            }
        }
        bool testbool;
        do
        {
            int compte = tmp.Count();
            foreach (PertTask l in tasks)
            {
                if (!tmp.Exists((PertTask x) => x.TaskId == l.Predecessor))
                {
                    continue;
                }
                IEnumerable<PertTask> temp = tmp.Where((PertTask x) => x.TaskId == l.Predecessor);
                foreach (PertTask t in temp)
                {
                    liste.Add(new PertTask
                    {
                        Predecessor = t.TaskId,
                        Duration = t.Duration + l.Duration,
                        TaskName = l.TaskName,
                        TaskId = l.TaskId
                    });
                }
            }
            foreach (PertTask l2 in liste)
            {
                List<PertTask> temp2 = tmp.Where((PertTask x) => x.TaskId == l2.Predecessor).ToList();
                foreach (PertTask t2 in temp2)
                {
                    tmp.Add(new PertTask
                    {
                        Predecessor = l2.Predecessor,
                        Duration = l2.Duration,
                        TaskName = l2.TaskName,
                        TaskId = l2.TaskId
                    });
                }
            }
            for (int i = 0; i < compte; i++)
            {
                tmp.RemoveAt(0);
            }
            testbool = false;
            foreach (PertTask l3 in tasks)
            {
                if (tmp.Exists((PertTask x) => x.TaskId == l3.Predecessor))
                {
                    testbool = true;
                    break;
                }
            }
        }
        while (testbool);
        goto IL_0389;
        IL_0389:
        for (int j = 0; j < liste.Count; j++)
        {
            for (int i2 = 1; i2 < liste.Count; i2++)
            {
                if (liste[j].TaskId == liste[i2].TaskId && i2 != j)
                {
                    if (liste[j].Duration > liste[i2].Duration)
                    {
                        liste.RemoveAt(i2);
                    }
                    else
                    {
                        liste.RemoveAt(j);
                    }
                }
            }
        }
        return liste;
    }

    public List<PertTask> CalculateFreeFloat(List<PertTask> tasks, List<PertTask> earliestDates, List<PertTask> totalFloat, List<PertTask> latestDates)
    {
        List<PertTask> liste = new List<PertTask>();
        List<PertTask> tmp = new List<PertTask>();
        List<PertTask> result = new List<PertTask>();
        foreach (PertTask l in tasks)
        {
            if (!tasks.Exists((PertTask x) => x.Predecessor == l.TaskId) && (tmp == null || !tmp.Exists((PertTask x) => x.TaskId == l.TaskId)))
            {
                tmp.Add(new PertTask
                {
                    Predecessor = l.Predecessor,
                    Duration = l.Duration,
                    TaskName = l.TaskName,
                    TaskId = l.TaskId
                });
            }
        }
        int max = earliestDates.Max((PertTask x) => x.Duration);
        foreach (PertTask l2 in tmp)
        {
            PertTask dates = earliestDates.First((PertTask x) => x.TaskId == l2.TaskId);
            liste.Add(new PertTask
            {
                Duration = max - dates.Duration,
                Predecessor = dates.Predecessor,
                TaskName = dates.TaskName,
                TaskId = dates.TaskId
            });
        }
        foreach (PertTask pt in tasks)
        {
            if (pt.Predecessor != "début")
            {
                PertTask ant = earliestDates.First((PertTask x) => x.TaskId == pt.Predecessor);
                PertTask tache = tasks.First((PertTask x) => x.TaskId == pt.TaskId);
                max = earliestDates.First((PertTask x) => x.TaskId == pt.TaskId).Duration;
                liste.Add(new PertTask
                {
                    Duration = max - pt.Duration - ant.Duration,
                    TaskName = ant.TaskName,
                    TaskId = ant.TaskId,
                    Predecessor = ant.Predecessor
                });
            }
        }
        foreach (PertTask l3 in liste)
        {
            if (liste.Exists((PertTask x) => x.TaskId == l3.TaskId))
            {
                max = liste.Where((PertTask x) => x.TaskId == l3.TaskId).Min((PertTask x) => x.Duration);
                PertTask value = liste.First((PertTask x) => x.TaskId == l3.TaskId && x.Duration == max);
                if (!result.Exists((PertTask x) => x.TaskId == l3.TaskId))
                {
                    result.Add(new PertTask
                    {
                        Duration = max,
                        Predecessor = value.Predecessor,
                        TaskName = value.TaskName,
                        TaskId = value.TaskId
                    });
                }
            }
            else
            {
                result.Add(new PertTask
                {
                    Duration = l3.Duration,
                    Predecessor = l3.Predecessor,
                    TaskName = l3.TaskName,
                    TaskId = l3.TaskId
                });
            }
        }
        return result;
    }

    public List<PertTask> CalculateLatestDates(List<PertTask> tasks, List<PertTask> earliestDates)
    {
        int total = 0;
        List<PertTask> liste = new List<PertTask>();
        List<PertTask> tmp = new List<PertTask>();
        earliestDates.Reverse();
        int max = earliestDates.Max((PertTask x) => x.Duration);
        foreach (PertTask l in tasks)
        {
            if (!tasks.Exists((PertTask x) => x.Predecessor == l.TaskId))
            {
                liste.Add(new PertTask
                {
                    Predecessor = l.Predecessor,
                    Duration = max - l.Duration,
                    TaskId = l.TaskId,
                    TaskName = l.TaskName
                });
                tmp.Add(new PertTask
                {
                    Predecessor = l.Predecessor,
                    Duration = max - l.Duration,
                    TaskId = l.TaskId,
                    TaskName = l.TaskName
                });
            }
        }
        bool testbool;
        do
        {
            int compteur = tmp.Count;
            total += compteur;
            foreach (PertTask t in tmp)
            {
                if (!tasks.Exists((PertTask x) => x.TaskId == t.Predecessor))
                {
                    continue;
                }
                List<PertTask> lst = tasks.Where((PertTask x) => x.TaskId == t.Predecessor).ToList();
                foreach (PertTask ant in lst)
                {
                    liste.Add(new PertTask
                    {
                        Duration = t.Duration - ant.Duration,
                        TaskId = ant.TaskId,
                        TaskName = ant.TaskName,
                        Predecessor = ant.Predecessor
                    });
                }
            }
            for (int j = 0; j < compteur; j++)
            {
                tmp.RemoveAt(0);
            }
            for (int i = total; i < liste.Count; i++)
            {
                tmp.Add(new PertTask
                {
                    Duration = liste[i].Duration,
                    TaskId = liste[i].TaskId,
                    TaskName = liste[i].TaskName,
                    Predecessor = liste[i].Predecessor
                });
            }
            testbool = false;
            foreach (PertTask l2 in tasks)
            {
                if (tmp.Exists((PertTask x) => x.TaskId == l2.Predecessor))
                {
                    testbool = true;
                    break;
                }
            }
        }
        while (testbool);
        List<PertTask> methode = new List<PertTask>();
        foreach (PertTask l3 in liste)
        {
            if (liste.Exists((PertTask x) => x.TaskId == l3.TaskId))
            {
                max = liste.Where((PertTask x) => x.TaskId == l3.TaskId).Min((PertTask x) => x.Duration);
                PertTask val = liste.Where((PertTask x) => x.TaskId == l3.TaskId && x.Duration == max).First();
                if (!methode.Exists((PertTask x) => x.TaskId == l3.TaskId))
                {
                    methode.Add(new PertTask
                    {
                        TaskId = val.TaskId,
                        Duration = val.Duration,
                        Predecessor = val.Predecessor,
                        TaskName = val.TaskName
                    });
                }
            }
            else
            {
                methode.Add(new PertTask
                {
                    TaskId = l3.TaskId,
                    Duration = l3.Duration,
                    Predecessor = l3.Predecessor,
                    TaskName = l3.TaskName
                });
            }
        }
        return methode;
    }

    public List<PertTask> CalculateTotalFloat(List<PertTask> tasks, List<PertTask> latestDates, List<PertTask> earliestDates)
    {
        List<PertTask> liste = new List<PertTask>();
        foreach (PertTask marge in latestDates)
        {
            int val1 = tasks.First((PertTask x) => x.TaskId == marge.TaskId).Duration;
            foreach (PertTask task in earliestDates)
            {
                if (task.TaskId == marge.TaskId)
                {
                    liste.Add(new PertTask
                    {
                        Duration = marge.Duration - (task.Duration - val1),
                        TaskId = marge.TaskId,
                        TaskName = task.TaskName,
                        Predecessor = task.Predecessor
                    });
                }
            }
        }
        List<PertTask> result = new List<PertTask>();
        foreach (PertTask task in liste)
        {
            if (liste.Exists((PertTask x) => x.TaskId == task.TaskId))
            {
                int max = liste.Where((PertTask x) => x.TaskId == task.TaskId).Min((PertTask x) => x.Duration);
                PertTask value = liste.Where((PertTask x) => x.TaskId == task.TaskId && x.Duration == max).First();
                if (!result.Exists((PertTask x) => x.TaskId == task.TaskId))
                {
                    result.Add(new PertTask
                    {
                        TaskId = value.TaskId,
                        Duration = value.Duration,
                        Predecessor = value.Predecessor,
                        TaskName = value.TaskName
                    });
                }
            }
            else
            {
                result.Add(new PertTask
                {
                    TaskId = task.TaskId,
                    Duration = task.Duration,
                    Predecessor = task.Predecessor,
                    TaskName = task.TaskName
                });
            }
        }
        return result;
    }
}
