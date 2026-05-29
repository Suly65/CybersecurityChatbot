// ============================================================
//  SentimentDetector.cs
//
//  Detects the emotional tone of a user's message and returns
//  an empathetic opening that the ChatBot prepends to its
//  cybersecurity response. This makes conversations feel more
//  natural rather than purely transactional.
// ============================================================

using System;
using System.Collections.Generic;

namespace CybersecurityChatbot
{
    // Supported sentiment categories
    internal enum Sentiment
    {
        Neutral,
        Worried,
        Curious,
        Frustrated,
        Happy
    }

    internal class SentimentDetector
    {
        // --------------------------------------------------
        // Fields
        // --------------------------------------------------

        // Maps each sentiment to the words that trigger it.
        // Using a dictionary keeps the mapping clean and easy to extend.
        private readonly Dictionary<Sentiment, List<string>> _triggers;
        private readonly Random _random = new Random();

        // --------------------------------------------------
        // Constructor
        // --------------------------------------------------

        public SentimentDetector()
        {
            _triggers = new Dictionary<Sentiment, List<string>>
            {
                [Sentiment.Worried] = new List<string>
                {
                    "worried", "scared", "afraid", "anxious", "nervous",
                    "unsafe", "terrified", "concerned", "frightened", "panicking"
                },

                [Sentiment.Curious] = new List<string>
                {
                    "curious", "wondering", "interested", "want to know",
                    "how does", "how do", "tell me more", "explain", "what is",
                    "what are", "can you explain", "i want to learn"
                },

                [Sentiment.Frustrated] = new List<string>
                {
                    "frustrated", "annoyed", "confused", "don't understand",
                    "do not understand", "cant figure", "cannot figure",
                    "this is hard", "difficult", "struggling", "lost"
                },

                [Sentiment.Happy] = new List<string>
                {
                    "great", "thanks", "helpful", "awesome", "love it",
                    "thank you", "excellent", "perfect", "amazing", "brilliant",
                    "good job", "well done", "appreciate"
                }
            };
        }

        // --------------------------------------------------
        // Public Methods
        // --------------------------------------------------

        /// <summary>
        /// Checks the input against each sentiment's trigger words.
        /// Returns the first matching Sentiment, or Neutral if none match.
        /// </summary>
        public Sentiment Detect(string input)
        {
            string lowered = input.ToLower();

            foreach (KeyValuePair<Sentiment, List<string>> entry in _triggers)
            {
                foreach (string trigger in entry.Value)
                {
                    if (lowered.Contains(trigger))
                        return entry.Key;
                }
            }

            return Sentiment.Neutral;
        }

        /// <summary>
        /// Returns an empathetic opening line for a given sentiment.
        /// Returns an empty string for Neutral so nothing is prepended.
        /// </summary>
        public string GetSentimentResponse(Sentiment sentiment)
        {
            return sentiment switch
            {
                Sentiment.Worried =>
                    PickOne(new[]
                    {
                        "It's completely understandable to feel that way — you're not alone. " +
                        "Let me share something that should help put your mind at ease.",

                        "I hear you. Cybersecurity can feel overwhelming, but small steps make " +
                        "a big difference. Here is what you should know:",

                        "Your concern shows you're taking this seriously, which is already a " +
                        "great start. Here is some guidance to help you stay protected:"
                    }),

                Sentiment.Curious =>
                    PickOne(new[]
                    {
                        "Great question — curiosity is the best tool in cybersecurity. Here is what you need to know:",

                        "I love the enthusiasm! Understanding this properly really does matter. Here we go:",

                        "Asking questions is exactly how you build good security habits. Here is a solid answer:"
                    }),

                Sentiment.Frustrated =>
                    PickOne(new[]
                    {
                        "I get it — some of this stuff is genuinely tricky at first. Let me break it down more clearly:",

                        "No worries at all, this is a lot to take in. Let me try explaining it differently:",

                        "Frustration is a normal part of learning anything new. Here is a simpler take on it:"
                    }),

                Sentiment.Happy =>
                    PickOne(new[]
                    {
                        "Glad to hear it! Here is something else that might be useful:",

                        "That's great to know. Here is another tip while we're at it:",

                        "Wonderful — stay curious and stay safe. Here is more to keep in mind:"
                    }),

                _ => string.Empty
            };
        }

        // --------------------------------------------------
        // Private Helpers
        // --------------------------------------------------

        private string PickOne(string[] options)
        {
            return options[_random.Next(options.Length)];
        }
    }
}
