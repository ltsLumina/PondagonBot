#region
using NetCord.Services.ApplicationCommands;
#endregion

public class StartupModule : ApplicationCommandModule<ApplicationCommandContext>
{
	// [SlashCommand("dox", "dox someone's email lol")]
	// public async Task<InteractionCallbackProperties<InteractionMessageProperties>> Dox(User user)
	// {
	// 	var initialMessage = InteractionCallback.Message(new () { Content = $"Doxing {user}...", Flags = MessageFlags.Ephemeral});
	// 	await Context.Interaction.SendResponseAsync(initialMessage);
	// 	
	// 	bool emailFound = user.Username != null;
	// 	
	// 	InteractionCallbackProperties<InteractionMessageProperties> foundEmailCallback = InteractionCallback.Message(new () { Content = $"{user}'s Email: {user.Email}"});
	// 	InteractionCallbackProperties<InteractionMessageProperties> failedToFindEmailCallback = InteractionCallback.Message(new () { Content = $"Couldn't find an email for {user}.", Flags = MessageFlags.Ephemeral});
	//
	// 	var resultCallback = emailFound ? foundEmailCallback : failedToFindEmailCallback;
	// 	await Context.Interaction.ModifyResponseAsync(options =>
	// 	{
	// 		options.Content = resultCallback.Data.Content;
	// 	});
	// 	return resultCallback;
	// }
}
