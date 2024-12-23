using FitnessBL.Exceptions;
using System;

namespace FitnessBL.Model
{
    public class CyclingSession
    {
        private int _duration;
        private int _averageWatt;
        private int _maximumWatt; 
        private int _averageCadence; 
        private int _maximumCadence; 
        private string _trainingType;

        public int CyclingSessionId { get; private set; }
        public Member Member { get; private set; }
        public DateTime Date { get; private set; }
        public string? Comment { get; private set; }

        public int Duration
        {
            get => _duration;
            private set
            {
                if (value <= 0)
                    throw new DomeinException("De duur van de sessie moet groter dan 0 minuten zijn.");
                _duration = value;
            }
        }

        public int AverageWatt
        {
            get => _averageWatt;
            private set
            {
                if (value < 0)
                    throw new DomeinException("Gemiddeld vermogen kan niet negatief zijn.");
                _averageWatt = value;
            }
        }

        public int MaximumWatt 
        {
            get => _maximumWatt;
            private set
            {
                if (value < 0 || value < _averageWatt)
                    throw new DomeinException("Maximaal vermogen moet positief zijn en groter of gelijk aan gemiddeld vermogen.");
                _maximumWatt = value;
            }
        }

        public int AverageCadence 
        {
            get => _averageCadence;
            private set
            {
                if (value < 0)
                    throw new DomeinException("Gemiddelde cadans kan niet negatief zijn.");
                _averageCadence = value;
            }
        }

        public int MaximumCadence 
        {
            get => _maximumCadence;
            private set
            {
                if (value < 0 || value < _averageCadence)
                    throw new DomeinException("Maximale cadans moet positief zijn en groter of gelijk aan gemiddelde cadans.");
                _maximumCadence = value;
            }
        }

        public string TrainingType
        {
            get => _trainingType;
            private set
            {
                var allowedTypes = new[] { "fun", "endurance", "interval", "recovery" };
                if (string.IsNullOrWhiteSpace(value) || !allowedTypes.Contains(value.ToLower()))
                    throw new DomeinException($"Ongeldig trainingstype. Toegestane types zijn: {string.Join(", ", allowedTypes)}.");
                _trainingType = value;
            }
        }

        public CyclingSession(int cyclingSessionId, Member member, DateTime date, int duration, int averageWatt, int maximumWatt, int averageCadence, int maximumCadence, string trainingType, string? comment = null)
        {
            if (member == null)
                throw new DomeinException("Member mag niet null zijn.");

            CyclingSessionId = cyclingSessionId;
            Member = member; 
            Date = date;
            Duration = duration;
            AverageWatt = averageWatt;
            MaximumWatt = maximumWatt;
            AverageCadence = averageCadence;
            MaximumCadence = maximumCadence;
            TrainingType = trainingType;
            Comment = comment;
        }
    }
}
