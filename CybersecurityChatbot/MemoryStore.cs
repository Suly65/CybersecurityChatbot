// ============================================================
//  MemoryStore.cs
//
//  Provides simple key-value memory so the chatbot can
//  remember things the user shares during the conversation
//  and reference them later for a personalised experience.
// ============================================================

using System;
using System.Collections.Generic;

namespace CybersecurityChatbot
{
    internal class MemoryStore
    {
        // --------------------------------------------------
        // Auto Properties
        // --------------------------------------------------

        public string UserName      { get; set; } = string.Empty;
        public string FavouriteTopic { get; set; } = string.Empty;

        // --------------------------------------------------
        // Fields
        // --------------------------------------------------

        // General-purpose store for anything beyond name and topic
        private readonly Dictionary<string, string> _store =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        // --------------------------------------------------
        // Public Methods
        // --------------------------------------------------

        /// <summary>Saves an arbitrary key-value pair into memory.</summary>
        public void Store(string key, string value)
        {
            _store[key] = value;
        }

        /// <summary>
        /// Retrieves a stored value by key.
        /// Returns an empty string if the key does not exist.
        /// </summary>
        public string Recall(string key)
        {
            return _store.TryGetValue(key, out string? value) ? value : string.Empty;
        }

        /// <summary>
        /// Builds a personalised opener using whatever the bot knows about the user.
        /// Used to make later responses feel contextually aware.
        /// </summary>
        public string GetPersonalisedOpener()
        {
            if (!string.IsNullOrEmpty(FavouriteTopic))
                return $"As someone interested in {FavouriteTopic}, this is especially relevant — ";

            if (!string.IsNullOrEmpty(UserName))
                return $"Good question, {UserName} — ";

            return string.Empty;
        }

        /// <summary>
        /// Checks whether the input contains a known interest phrase
        /// and extracts the topic if found. Returns true if a topic was stored.
        /// </summary>
        public bool TryExtractTopic(string input)
        {
            string lowered = input.ToLower();

            string[] markers = { "interested in", "i like", "i love", "i enjoy", "tell me about", "i care about" };

            foreach (string marker in markers)
            {
                int index = lowered.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
                if (index >= 0)
                {
                    string after = input.Substring(index + marker.Length).Trim(' ', '.', ',', '!', '?');
                    if (!string.IsNullOrWhiteSpace(after))
                    {
                        FavouriteTopic = after;
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
