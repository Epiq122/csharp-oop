var medicalAppointment = new MedicalAppointment(
    "Bucky", new DateTime(2026, 3, 11));

//overwrite month and day
medicalAppointment.OverwriteMonthAndDay(5, 1);

// add a given number of months and days
medicalAppointment.MoveByMonthsAndDays(1, 2);

internal class MedicalAppointment
{
    private DateTime _date;
    private string _patientName;

    public MedicalAppointment(string patientName, DateTime date)
    {
        _patientName = patientName;
        _date = date;
    }

    public void Reschedule(DateTime date)
    {
        _date = date;
    }

    // public void Reschedule(int month, int day)
    // {
    //     _date = new DateTime(_date.Year, month, day);
    // }
    //
    // public void Reschedule(int monthsToAdd, int daysToAdd)
    // {
    //     _date = new DateTime(_date.Year, _date.Month + monthsToAdd, _date.Day + daysToAdd);
    // }

    public void OverwriteMonthAndDay(int month, int day)
    {
        _date = new DateTime(_date.Year, month, day);
    }

    public void MoveByMonthsAndDays(int monthsToAdd, int daysToAdd)
    {
        _date = new DateTime(_date.Year, _date.Month + monthsToAdd, _date.Day + daysToAdd);
    }
}