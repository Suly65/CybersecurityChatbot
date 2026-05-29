// ============================================================
//  MainWindow.xaml.cs
//
//  Code-behind for the main WPF window. This file is intentionally
//  kept thin — its only responsibilities are:
//    1. Initialise the ChatBot and play the startup sequence.
//    2. React to user interface events (button click, Enter key).
//    3. Append messages to the chat panel and keep it scrolled.
//
//  All chatbot logic lives in ChatBot.cs, KeywordResponder.cs,
//  SentimentDetector.cs, and MemoryStore.cs.
// ============================================================

using System;
using System.IO;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CybersecurityChatbot
{
    public partial class MainWindow : Window
    {
        // --------------------------------------------------
        // Fields
        // --------------------------------------------------

        private readonly ChatBot _chatBot;

        // --------------------------------------------------
        // Constructor
        // --------------------------------------------------

        public MainWindow()
        {
            InitializeComponent();

            _chatBot = new ChatBot();

            // Startup sequence — order matters
            LoadAsciiArt();
            PlayVoiceGreeting();
            ShowBotGreeting();
        }

        // --------------------------------------------------
        // Event Handlers
        // --------------------------------------------------

        /// <summary>
        /// Sends the current input when the Send button is clicked.
        /// </summary>
        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            SendMessage();
        }

        /// <summary>
        /// Sends the current input when the user presses Enter in the TextBox.
        /// Shift+Enter is intentionally not intercepted so users can't multi-line
        /// by accident — keeping the chat flow clean.
        /// </summary>
        private void UserInputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                SendMessage();
            }
        }

        // --------------------------------------------------
        // Core Chat Methods
        // --------------------------------------------------

        /// <summary>
        /// Reads the input box, passes the text to ChatBot.ProcessInput(),
        /// and renders both the user bubble and the bot response bubble.
        /// </summary>
        private void SendMessage()
        {
            string input = UserInputBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
                return;

            // Display what the user typed
            AppendUserMessage(input);

            // Clear input early so it feels responsive
            UserInputBox.Clear();

            // Get the bot's response and display it
            string response = _chatBot.ProcessInput(input);
            AppendBotMessage(response);

            // Update the memory ribbon with the user's name once known
            UpdateMemoryIndicator();

            // Scroll to the bottom so the latest message is always visible
            ChatScrollViewer.ScrollToBottom();
        }

        // --------------------------------------------------
        // Message Rendering
        // --------------------------------------------------

        /// <summary>
        /// Appends a user message bubble to the chat panel (right-aligned, cyan).
        /// </summary>
        private void AppendUserMessage(string text)
        {
            Border bubble = CreateBubble(
                text,
                background:  Color.FromRgb(0, 77, 102),
                foreground:  Colors.White,
                align:       HorizontalAlignment.Right,
                labelText:   "You",
                labelColor:  Color.FromRgb(0, 180, 216));

            ChatPanel.Children.Add(bubble);
        }

        /// <summary>
        /// Appends a bot message bubble to the chat panel (left-aligned, dark).
        /// </summary>
        private void AppendBotMessage(string text)
        {
            Border bubble = CreateBubble(
                text,
                background:  Color.FromRgb(22, 27, 34),
                foreground:  Color.FromRgb(230, 237, 243),
                align:       HorizontalAlignment.Left,
                labelText:   "CyberBot",
                labelColor:  Color.FromRgb(0, 180, 216));

            ChatPanel.Children.Add(bubble);
        }

        /// <summary>
        /// Builds a styled message bubble with a sender label above the text.
        /// </summary>
        private static Border CreateBubble(
            string             text,
            Color              background,
            Color              foreground,
            HorizontalAlignment align,
            string             labelText,
            Color              labelColor)
        {
            // Sender label (e.g. "CyberBot" or "You")
            TextBlock label = new TextBlock
            {
                Text             = labelText,
                FontFamily       = new FontFamily("Segoe UI, Arial"),
                FontSize         = 11,
                FontWeight       = FontWeights.SemiBold,
                Foreground       = new SolidColorBrush(labelColor),
                Margin           = new Thickness(0, 0, 0, 4),
                HorizontalAlignment = align == HorizontalAlignment.Left
                                      ? HorizontalAlignment.Left
                                      : HorizontalAlignment.Right
            };

            // Message content
            TextBlock content = new TextBlock
            {
                Text             = text,
                FontFamily       = new FontFamily("Segoe UI, Arial"),
                FontSize         = 14,
                Foreground       = new SolidColorBrush(foreground),
                TextWrapping     = TextWrapping.Wrap,
                LineHeight       = 22
            };

            // Inner stack — label on top, message below
            StackPanel inner = new StackPanel
            {
                Orientation = Orientation.Vertical
            };
            inner.Children.Add(label);
            inner.Children.Add(content);

            // Outer bubble border
            Border bubble = new Border
            {
                Background          = new SolidColorBrush(background),
                CornerRadius        = new CornerRadius(10),
                Padding             = new Thickness(14, 10, 14, 10),
                Margin              = new Thickness(
                                          align == HorizontalAlignment.Left ? 0 : 80,
                                          4, 
                                          align == HorizontalAlignment.Left ? 80 : 0, 
                                          4),
                HorizontalAlignment = align,
                Child               = inner,
                MaxWidth            = 680
            };

            return bubble;
        }

        // --------------------------------------------------
        // Startup Sequence Helpers
        // --------------------------------------------------

        /// <summary>
        /// Loads the ASCII art logo into the header TextBlock.
        /// Using a separate method keeps the constructor uncluttered.
        /// </summary>
        private void LoadAsciiArt()
        {
            AsciiArtBlock.Text =
                "   _____      _               ____        _   \n" +
                "  / ____|    | |             |  _ \\      | |  \n" +
                " | |    _   _| |__   ___ _ __| |_) | ___ | |_ \n" +
                " | |   | | | | '_ \\ / _ \\ '__|  _ < / _ \\| __|\n" +
                " | |___| |_| | |_) |  __/ |  | |_) | (_) | |_ \n" +
                "  \\_____\\__, |_.__/ \\___|_|  |____/ \\___/ \\__|\n" +
                "         __/ |                                 \n" +
                "        |___/    CYBERSECURITY AWARENESS BOT   ";
        }

        /// <summary>
        /// Attempts to play greeting.wav from the application directory.
        /// If the file is missing or playback fails, execution continues normally.
        /// </summary>
        private static void PlayVoiceGreeting()
        {
            string wavPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "greeting.wav");

            if (!File.Exists(wavPath))
                return;

            try
            {
                using SoundPlayer player = new SoundPlayer(wavPath);
                player.Play(); // Non-blocking so the window can finish loading
            }
            catch
            {
                // Audio failure must never prevent the app from running
            }
        }

        /// <summary>
        /// Fetches the bot's opening greeting and appends it to the chat.
        /// Called once during window initialisation.
        /// </summary>
        private void ShowBotGreeting()
        {
            string greeting = _chatBot.GetGreeting();
            AppendBotMessage(greeting);
        }

        /// <summary>
        /// Updates the memory indicator ribbon to reflect the user's name
        /// and favourite topic once they have been captured during the session.
        /// </summary>
        private void UpdateMemoryIndicator()
        {
            string name  = _chatBot.UserName;
            string topic = _chatBot.FavouriteTopic;

            if (string.IsNullOrEmpty(name))
            {
                MemoryIndicator.Text = "🔒  No active session — send a message to begin";
                return;
            }

            string indicator = $"🔒  Chatting with: {name}";

            if (!string.IsNullOrEmpty(topic))
                indicator += $"  •  Favourite topic: {topic}";

            MemoryIndicator.Text = indicator;
        }
    }
}
