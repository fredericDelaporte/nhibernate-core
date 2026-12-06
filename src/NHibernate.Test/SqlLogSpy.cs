namespace NHibernate.Test
{
	/// <summary>
	/// A disposible object that taps into the "NHibernate.SQL" logger and
	/// collection the log entries being logged.  This class should be used
	/// with a C# using-statement
	/// </summary>
	public class SqlLogSpy : LogSpy
	{
		// No change to async.
		public SqlLogSpy()
			: base("NHibernate.SQL")
		{ }
	}
}
