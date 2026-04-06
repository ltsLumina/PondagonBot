#region
using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
#endregion

namespace PondagonBot;

public enum Animal
{
	Dog,
	Cat,
	Fish,
	[SlashCommandChoice(Name = "Guinea Pig")]
	GuineaPig,
}

public class ExampleModule : ApplicationCommandModule<ApplicationCommandContext>
{
	#region Examples
	/**
	 * Slash commands are application commands that are invoked by typing a slash (/) in the chat input box. They allow users to interact with your application.
	 * <remarks> Note that names of slash commands must be lowercase. </remarks>
	 */
	[SlashCommand("ping", "Replies with 'Pong!'")]
	public static string Ping() => "Pong!";

	/**
	 * User commands are application commands that appear on the context menu (right click or tap) of users. They are a great way to surface quick actions for your app that target users.
	 */
	[UserCommand("ID")]
	public static string Id(User user) => user.Id.ToString();

	/**
	 * Message commands are application commands that appear on the context menu (right click or tap) of messages. They are a great way to surface quick actions for your app that target messages.
	 */
	[MessageCommand("Timestamp")]
	public static string Timestamp(RestMessage message) => message.CreatedAt.ToString();
	#endregion

	#region Slash Commands
	[SlashCommand("power", "Raises a number to a power")]
	public static string Power([SlashCommandParameter(Name = "base", Description = "The base")] double @base, [SlashCommandParameter(Description = "The power")] double power = 2) => $"Result: {Math.Pow(@base, power)}";

	[SlashCommand("animal", "Sends animal you selected")]
	public static string Animal(Animal animal) => animal.ToString();
	#endregion
}
