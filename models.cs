using System;

namespace ResponsiJunproAL
{
    public class Project
    {
        private int _idProject;
        private string _projectName;
        private string _client;
        private decimal _budget;

        public int IdProject { get { return _idProject; } set { _idProject = value; } }
        public string ProjectName { get { return _projectName; } set { _projectName = value; } }
        public string Client { get { return _client; } set { _client = value; } }
        public decimal Budget { get { return _budget; } set { _budget = value; } }

        public override string ToString()
        {
            return _projectName;
        }
    }

    public abstract class Developer
    {
        private int _idDev;
        private int _idProject;
        private string _projectName;
        private string _devName;
        private string _contractStatus;
        private int _featuresCompleted;
        private int _bugCount;

        public int IdDev { get { return _idDev; } protected set { _idDev = value; } }
        public int IdProject { get { return _idProject; } protected set { _idProject = value; } }
        public string ProjectName { get { return _projectName; } protected set { _projectName = value; } }
        public string DevName { get { return _devName; } protected set { _devName = value; } }
        public string ContractStatus { get { return _contractStatus; } protected set { _contractStatus = value; } }
        public int FeaturesCompleted { get { return _featuresCompleted; } protected set { _featuresCompleted = value; } }
        public int BugCount { get { return _bugCount; } protected set { _bugCount = value; } }

        protected Developer(int idDev, int idProject, string projectName, string devName, string status, int features, int bugs)
        {
            _idDev = idDev;
            _idProject = idProject;
            _projectName = projectName;
            _devName = devName;
            _contractStatus = status;
            _featuresCompleted = features;
            _bugCount = bugs;
        }

        public abstract double CalculateScore();
        public abstract decimal CalculateTotalSalary();

        public static Developer Create(int idDev, int idProject, string projectName, string devName, string status, int features, int bugs)
        {
            if (string.Equals(status, "Fulltime", StringComparison.OrdinalIgnoreCase))
            {
                return new FullTimeDeveloper(idDev, idProject, projectName, devName, features, bugs);
            }
            return new FreelanceDeveloper(idDev, idProject, projectName, devName, features, bugs);
        }
    }

    public class FullTimeDeveloper : Developer
    {
        private const decimal BaseSalary = 5000000m;

        public FullTimeDeveloper(int idDev, int idProject, string projectName, string devName, int features, int bugs)
            : base(idDev, idProject, projectName, devName, "Fulltime", features, bugs)
        {
        }

        public override double CalculateScore()
        {
            double score = (10.0 * FeaturesCompleted) - (5.0 * BugCount);
            return score < 0 ? 0 : score;
        }

        public override decimal CalculateTotalSalary()
        {
            return BaseSalary + ((decimal)CalculateScore() * 20000m);
        }
    }

    public class FreelanceDeveloper : Developer
    {
        public FreelanceDeveloper(int idDev, int idProject, string projectName, string devName, int features, int bugs)
            : base(idDev, idProject, projectName, devName, "Freelance", features, bugs)
        {
        }

        public override double CalculateScore()
        {
            if (FeaturesCompleted <= 0) return 0;
            double score = 100.0 * (1.0 - ((2.0 * BugCount) / (3.0 * FeaturesCompleted)));
            return score < 0 ? 0 : score;
        }

        public override decimal CalculateTotalSalary()
        {
            double score = CalculateScore();
            decimal rate;
            if (score >= 80) rate = 500000m;
            else if (score >= 50) rate = 400000m;
            else rate = 250000m;

            return rate * FeaturesCompleted;
        }
    }
}