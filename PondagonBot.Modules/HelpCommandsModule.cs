#region
using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using PondagonBot.Modules;
#endregion

[SlashCommand("help", "Beg someone for help with something.")]
public class HelpCommandsModule : ApplicationCommandModule<ApplicationCommandContext>
{
	string GetHelpIntro(User user) => $"## Hey, {user}, {Context.User} wants your attention!";

	[SubSlashCommand("alex", "Beg Alex for help with something.")]
	public string HelpAlex(string message) => GetHelpIntro(Helpers.ALEX) + $"\n{message}";

	[SubSlashCommand("netcode", "Beg for netcode help.")]
	public string HelpNetcode() => "don't even fucking bother it's a lost cause";

	[SubSlashCommand("dm", "Beg for help in DM.")]
	public async Task<InteractionCallbackProperties<InteractionMessageProperties>> HelpDm(User user)
	{
		DMChannel dmChannelAsync = await user.GetDMChannelAsync();
		await dmChannelAsync.SendMessageAsync($"Hey, {user}, {Context.User} wants your attention!");

		InteractionCallbackProperties<InteractionMessageProperties> callback = InteractionCallback.Message(new () { Content = $"Sent a DM to {user} asking for help!", Flags = MessageFlags.Ephemeral });
		return callback;
	}

	[SubSlashCommand("someone", "Beg someone for help with something.")]
	public class SomeoneModule : ApplicationCommandModule<ApplicationCommandContext>
	{
		string GetHelpIntro(User user) => $"## Hey, {user}, {Context.User} wants your attention";

		[SubSlashCommand("user", "Beg a user for help with something.")]
		public string HelpUser(User user, string message) => $"{GetHelpIntro(user)}!" + $"\n{message}";

		[SubSlashCommand("topic", "Beg someone for help with a topic.")]
		public string HelpTopic(User user, string topic, string message) => $"{GetHelpIntro(user).TrimEnd("!")} about {topic}!" + $"\n{message}";
	}
}
