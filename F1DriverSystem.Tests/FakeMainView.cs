using System;
using System.Collections.Generic;
using F1DriverSystem.Shared;

namespace F1DriverSystem.Tests
{
    /// <summary>
    /// Тестовая заглушка IMainView для проверки MainPresenter без WinForms.
    /// </summary>
    internal sealed class FakeMainView : IMainView
    {
        public event EventHandler LoadDriversRequested;
        public event EventHandler AddDriverRequested;
        public event EventHandler EditDriverRequested;
        public event EventHandler DeleteDriverRequested;
        public event EventHandler FilterByTeamRequested;
        public event EventHandler ResetFilterRequested;
        public event EventHandler CalculateAverageRequested;

        public DriverDto SelectedDriver { get; set; }
        public string FilterTeam { get; set; }
        public DriverDto NextInput { get; set; }
        public bool AcceptInput { get; set; } = true;

        public IReadOnlyList<DriverDto> ShownDrivers { get; private set; }
        public IReadOnlyList<string> Teams { get; private set; }
        public double? ShownAverage { get; private set; }
        public string LastMessage { get; private set; }
        public string LastError { get; private set; }
        public int ShowDriversCount { get; private set; }

        public void ShowDrivers(IReadOnlyList<DriverDto> drivers)
        {
            ShownDrivers = drivers;
            ShowDriversCount++;
        }

        public void ShowAveragePoints(double average)
        {
            ShownAverage = average;
        }

        public void SetTeams(IReadOnlyList<string> teams)
        {
            Teams = teams;
        }

        public void ShowMessage(string message)
        {
            LastMessage = message;
        }

        public void ShowError(string message)
        {
            LastError = message;
        }

        public bool RequestDriverInput(DriverDto initial, out DriverDto result)
        {
            if (AcceptInput)
            {
                result = NextInput;
                return true;
            }
            result = null;
            return false;
        }

        public void RaiseLoad() { LoadDriversRequested?.Invoke(this, EventArgs.Empty); }
        public void RaiseAdd() { AddDriverRequested?.Invoke(this, EventArgs.Empty); }
        public void RaiseEdit() { EditDriverRequested?.Invoke(this, EventArgs.Empty); }
        public void RaiseDelete() { DeleteDriverRequested?.Invoke(this, EventArgs.Empty); }
        public void RaiseFilter() { FilterByTeamRequested?.Invoke(this, EventArgs.Empty); }
        public void RaiseResetFilter() { ResetFilterRequested?.Invoke(this, EventArgs.Empty); }
        public void RaiseCalculateAverage() { CalculateAverageRequested?.Invoke(this, EventArgs.Empty); }
    }
}
