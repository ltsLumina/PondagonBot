#region
using NetCord;
#endregion

namespace PondagonBot.Modules;

public record Helpers
{
	public const long ALEX_ID = 287272193946288129;
	public readonly static User ALEX = new (new () { Id = ALEX_ID, Username = "Alex" }, new (new ()));
}
