using System;
using System.Collections.Generic;

namespace SoinsPreop.Core
{
    public enum StepStatus
    {
        Missing = 0,  
        OnTime = 1,   
        Early = 2,    
        Late = 3,     
        Repeat = 4    
    }

    public enum Decision
    {
        None = 0,
        Continue = 1,      
        CallSurgeon = 2    
    }

    [Serializable]
    public class StepSpec
    {
        public string Id;
        public string Text;
        public bool Critical;
        public int Weight;
        public string[] MustFollow;

        public StepSpec(string id, string text, bool critical, int weight, params string[] mustFollow)
        {
            Id = id;
            Text = text;
            Critical = critical;
            Weight = weight;
            MustFollow = mustFollow ?? new string[0];
        }
    }

    [Serializable]
    public class JournalEntry
    {
        public float Time;          
        public string StepId;
        public StepStatus Status;
        public string Note;         
        public string WallClock;    
    }

    public class StepResult
    {
        public StepSpec Spec;
        public StepStatus Status;
        public float Time;         
        public string Note;
    }

    public class Report
    {
        public List<StepResult> Steps = new List<StepResult>();
        public List<StepSpec> MissingCritical = new List<StepSpec>();
        public List<string> OrderFaults = new List<string>();
        public List<JournalEntry> Timeline = new List<JournalEntry>();
        public int Points;
        public int MaxPoints;
        public int Score;              
        public bool Passed;
        public bool DecisionCorrect;
        public Decision Decision;
        public Decision Expected;
    }
}
