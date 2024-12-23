using FitnessBL.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessBL.Model
{
    public class FitnessProgram
    {
        private string _name;
        private string _target;
        private int _maxMembers;

        public string ProgramCode { get; private set; }

        public string Name
        {
            get => _name;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new DomeinException("De naam van het programma mag niet leeg zijn.");
                _name = value;
            }
        }

        public string Target
        {
            get => _target;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new DomeinException("Het doelpubliek mag niet leeg zijn.");
                _target = value;
            }
        }

        public DateTime StartDate { get; private set; }

        public int MaxMembers
        {
            get => _maxMembers;
            private set
            {
                if (value <= 0)
                    throw new DomeinException("Het maximum aantal leden moet groter dan 0 zijn.");
                _maxMembers = value;
            }
        }

        public FitnessProgram(string programCode, string name, string target, DateTime startDate, int maxMembers)
        {
            ProgramCode = programCode;
            Name = name;
            Target = target;
            StartDate = startDate;
            MaxMembers = maxMembers;
        }

        public void UpdateProgramDetails(string name, string target, DateTime startDate, int maxMembers)
        {
            Name = name;
            Target = target;
            StartDate = startDate;
            MaxMembers = maxMembers;
        }

    }
}
