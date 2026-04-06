#region
using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
#endregion

[SlashCommand("meeting", "Schedule meetings with people!")]
public class MeetingCommandsModule : ApplicationCommandModule<ApplicationCommandContext>
{
	[SubSlashCommand("schedule", "Schedule a meeting.")]
	public class ScheduleModule : ApplicationCommandModule<ApplicationCommandContext>
	{
		[SubSlashCommand("user", "Schedule a meeting with a user.")]
		public async Task<InteractionCallbackProperties<InteractionMessageProperties>> ScheduleMeeting(User user, VoiceGuildChannel channel, [SlashCommandParameter(MaxLength = 50)] string topic, [SlashCommandParameter(MinValue = 1, MaxValue = 1440)] int MinutesFromNow)
		{
			string TargetUsername = user.Username;
			return await ScheduleMeetingAsync($"Meeting between {Context.User.Username} and {TargetUsername}", user.ToString(), channel, topic, MinutesFromNow);
		}

		[SubSlashCommand("role", "Schedule a meeting with members of a role.")]
		public async Task<InteractionCallbackProperties<InteractionMessageProperties>> ScheduleMeeting(Role role, VoiceGuildChannel channel, [SlashCommandParameter(MaxLength = 50)] string topic, [SlashCommandParameter(MinValue = 1, MaxValue = 1440)] int MinutesFromNow)
		{
			string TargetRoleName = role.Name;
			return await ScheduleMeetingAsync($"Meeting between {Context.User.Username} and members of {TargetRoleName}", $"members of {role}", channel, topic, MinutesFromNow);
		}

		async Task<InteractionCallbackProperties<InteractionMessageProperties>> ScheduleMeetingAsync
		(
				string meetingTitle, string responseTarget, VoiceGuildChannel channel, string topic,
				int minutesFromNow
		)
		{
			if (Context.Guild is not null)
			{
				Task<GuildScheduledEvent> guildScheduledEventAsync = Context.Client.Rest.CreateGuildScheduledEventAsync
				(Context.Guild.Id, new ("Help DM", GuildScheduledEventPrivacyLevel.GuildOnly, DateTimeOffset.UtcNow, GuildScheduledEventEntityType.Voice)
				 { Name = meetingTitle,
				   Description = topic,
				   ScheduledStartTime = DateTimeOffset.UtcNow.AddMinutes(minutesFromNow),
				   EntityType = GuildScheduledEventEntityType.Voice,
				   ChannelId = channel.Id,
				   PrivacyLevel = GuildScheduledEventPrivacyLevel.GuildOnly });

				string interestURL = $"https://discord.com/events/{Context.Guild.Id}/{guildScheduledEventAsync.Result.Id}";
				await guildScheduledEventAsync;

				InteractionCallbackProperties<InteractionMessageProperties> interestCallback = InteractionCallback.Message
						(new () { Content = $"## Scheduled a meeting between {Context.User} and {responseTarget} about \"{topic}\"! " + $"\n### Click [Interested](<{interestURL}>) if you are available.", Flags = MessageFlags.Urgent });

				await Context.Interaction.SendResponseAsync(interestCallback);
			}

			return InteractionCallback.Message(new () { Content = $"Scheduled a meeting with {responseTarget} about {topic}!" });
		}
	}
}
