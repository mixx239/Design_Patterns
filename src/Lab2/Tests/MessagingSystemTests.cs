using Itmo.ObjectOrientedProgramming.Lab2.Archivers;
using Itmo.ObjectOrientedProgramming.Lab2.Formatters;
using Itmo.ObjectOrientedProgramming.Lab2.Loggers;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;
using Itmo.ObjectOrientedProgramming.Lab2.Users;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class MessagingSystemTests
{
    [Fact]
    public void MessageReceived_Success_MessageNotRead()
    {
        // Arrange
        var user = new User("N");
        var recipient = new UserRecipient(user);

        // Act
        recipient.Receive(new Message("Title text", "text", Importance.Low));

        // Assert
        Assert.False(user.IncomingMessages[0].IsRead);
    }

    [Fact]
    public void MessageReceived_Success_MessageMarkedAsRead()
    {
        // Arrange
        var user = new User("N");
        var recipient = new UserRecipient(user);
        var message = new Message("Title text", "text", Importance.Low);

        // Act
        recipient.Receive(message);
        MarkAsReadResult result = user.MarkAsRead(message);

        // Assert
        Assert.IsType<MarkAsReadResult.Success>(result);
    }

    [Fact]
    public void MessageMarkedAsRead_Fail_MessageMarkedAsReadAgain()
    {
        // Arrange
        var user = new User("N");
        var recipient = new UserRecipient(user);
        var message = new Message("Title text", "text", Importance.Low);

        // Act
        recipient.Receive(message);
        user.MarkAsRead(message);
        MarkAsReadResult result = user.MarkAsRead(message);

        // Assert
        Assert.IsType<MarkAsReadResult.Fail>(result);
    }

    [Fact]
    public void FilterBlocksMessage_Success_LowImportance()
    {
        // Arrange
        IRecipient recipient = Substitute.For<IRecipient>();
        var filterRecipient = new FilterRecipient(recipient, Importance.Medium);
        var message = new Message("Title text", "text", Importance.Low);

        // Act
        filterRecipient.Receive(message);

        // Assert
        Assert.Empty(recipient.ReceivedCalls());
    }

    [Fact]
    public void LoggerRecipient_Success_WriteLogs()
    {
        // Arrange
        var user = new User("N");
        var recipient = new UserRecipient(user);
        ILogger logger = Substitute.For<ILogger>();
        var loggerRecipient = new LoggerRecipient(logger, recipient);
        var message = new Message("Title text", "text", Importance.Low);

        // Act
        loggerRecipient.Receive(message);

        // Assert
        logger.Received().Log(message.Title);
    }

    [Fact]
    public void FormattingArchiver_Success_MessageWritten()
    {
        // Arrange
        IFormatter formatter = Substitute.For<IFormatter>();
        IFormatter markdownFormatter = new MarkdownFormatter(formatter);
        var archiver = new FormattingArchiver(markdownFormatter);
        var archiverRecipient = new ArchiverRecipient(archiver);
        var message = new Message("Title text", "text", Importance.Low);

        // Act
        archiverRecipient.Receive(message);

        // Assert
        formatter.Received().WriteTitle("### Title text");
        formatter.Received().WriteBody("text");
    }

    [Fact]
    public void TwoRecipients_Success_OneRecipientFilteredMessage()
    {
        // Arrange
        var user = new User("N");
        var recipient = new UserRecipient(user);
        var filterRecipient = new FilterRecipient(new UserRecipient(user), Importance.High);
        var message = new Message("Title text", "text", Importance.Low);

        // Act
        recipient.Receive(message);
        filterRecipient.Receive(message);

        // Assert
        Assert.Single(user.IncomingMessages);
    }
}