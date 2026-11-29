using Lingo.Domain.Learner;

namespace Lingo.Domain.Curriculum;

public enum LessonKind
{
    Words,
    Phrases,
    Review
}

public sealed record TokenRef(string Ref, string? PinyinOverride = null)
{
    public static implicit operator TokenRef(string r) => new(r);
}

public sealed record SentenceTemplate(
    string Id,
    IReadOnlyList<TokenRef> Tokens,
    string EnglishTemplate,
    string? LiteralTemplate = null);

public sealed record DialogueTurnTemplate(
    string Speaker, // "partner" | "user"
    string? CueTemplate, // Prompt shown to user when Speaker == "user"
    SentenceTemplate Sentence);

public sealed record DialogueTemplate(
    string Id,
    string PartnerName,
    string PartnerEmoji,
    string Title,
    IReadOnlyList<DialogueTurnTemplate> Turns);

public sealed record LessonDefinition(
    string Id,
    string BlockId,
    LessonKind Kind,
    string Title,
    IReadOnlyList<string> NewWords,
    IReadOnlyList<string> ReviewWords,
    IReadOnlyList<SentenceTemplate> Sentences,
    bool IsIntroSummary = false,
    IReadOnlyList<DialogueTemplate>? Dialogues = null);

public sealed record BlockDefinition(
    string Id,
    string Title,
    string Emoji,
    string Description,
    IReadOnlyList<LessonDefinition> Lessons,
    bool ComingSoon = false,
    Func<LearnerProfile, DateOnly, string>? TeaserFactory = null);

public static class CurriculumCatalog
{
    private static readonly TokenRef BuSandhi = new("bu", "bú");

    public static readonly BlockDefinition Block1 = new(
        Id: "b1",
        Title: "Introducing yourself",
        Emoji: "👋",
        Description: "Say hello, your name, where you are from, where you live, what you do and what you like.",
        Lessons:
        [
            new("b1-l1", "b1", LessonKind.Words, "Hello & goodbye",
                ["ni", "wo", "hao", "hen", "xiexie", "zaijian"],
                [],
                [
                    new("b1-l1-s1", ["ni", "hao", "!"], "Hello!", "You good!"),
                    new("b1-l1-s2", ["xiexie", ",", "zaijian", "!"], "Thanks, goodbye!"),
                ]),
            new("b1-l2", "b1", LessonKind.Phrases, "How are you?",
                ["ma"],
                ["ni", "wo", "hao", "hen", "xiexie", "zaijian"],
                [
                    new("b1-l2-s1", ["ni", "hao", "ma", "?"], "How are you?", "You good (question)?"),
                    new("b1-l2-s2", ["ni", "hao", "!", "ni", "hao", "ma", "?"], "Hello! How are you?", "You good! You good (question)?"),
                    new("b1-l2-s3", ["wo", "hen", "hao", "."], "I'm good.", "I very good."),
                    new("b1-l2-s4", ["wo", "hen", "hao", ",", "xiexie", "!"], "I'm good, thank you!", "I very good, thank you!"),
                    new("b1-l2-s5", ["hao", ",", "xiexie", ",", "zaijian", "!"], "OK, thanks, goodbye!"),
                ]),
            new("b1-l3", "b1", LessonKind.Words, "Your name",
                ["{name}", "jiao", "shenme", "mingzi", "shi", "de", "ne"],
                ["ni", "wo"],
                [
                    new("b1-l3-s1", ["wo", "jiao", "{name}", "."], "I'm {name}.", "I am called {name}."),
                ]),
            new("b1-l4", "b1", LessonKind.Phrases, "What's your name?",
                ["renshi", "gaoxing"],
                ["jiao", "shenme", "mingzi", "shi", "de", "ne", "ni", "wo", "hao", "hen"],
                [
                    new("b1-l4-s1", ["ni", "jiao", "shenme", "mingzi", "?"], "What's your name?", "You are called what name?"),
                    new("b1-l4-s2", ["wo", "jiao", "{name}", "."], "I'm {name}.", "I am called {name}."),
                    new("b1-l4-s3", ["wo", "de", "mingzi", "shi", "{name}", "."], "My name is {name}."),
                    new("b1-l4-s4", ["ni", "hao", ",", "wo", "jiao", "{name}", "."], "Hi, I'm {name}.", "You good, I am called {name}."),
                    new("b1-l4-s5", ["wo", "jiao", "{name}", ",", "ni", "ne", "?"], "I'm {name}, and you?"),
                    new("b1-l4-s6", ["hen", "gaoxing", "renshi", "ni", "!"], "Nice to meet you!", "Very glad to get to know you!"),
                ]),
            new("b1-l5", "b1", LessonKind.Words, "Where you are from",
                ["na", "guo", "ren", "{country}", "{nationality}", "bu"],
                ["shi", "wo", "ni"],
                [
                    new("b1-l5-s1", ["wo", "shi", "{nationality}", "."], "I'm {nationality}.", "I am {country} person."),
                ]),
            new("b1-l6", "b1", LessonKind.Phrases, "Which country?",
                ["ye", "{otherNationality}"],
                ["na", "guo", "ren", "{country}", "{nationality}", "bu", "shi", "ma", "ne", "jiao", "{name}"],
                [
                    new("b1-l6-s1", ["ni", "shi", "na", "guo", "ren", "?"], "Where are you from?", "You are which country person?"),
                    new("b1-l6-s2", ["wo", "shi", "{nationality}", "."], "I'm {nationality}.", "I am {country} person."),
                    new("b1-l6-s3", ["ni", "shi", "{nationality}", "ma", "?"], "Are you {nationality}?"),
                    new("b1-l6-s4", ["wo", BuSandhi, "shi", "{otherNationality}", "."], "I'm not {otherNationality}.", "I not am {otherCountry} person. (bù → bú before shì)"),
                    new("b1-l6-s5", ["wo", "ye", "shi", "{nationality}", "."], "I'm {nationality} too.", "I also am {country} person."),
                    new("b1-l6-s6", ["wo", "jiao", "{name}", ",", "wo", "shi", "{nationality}", "."], "I'm {name}, I'm {nationality}."),
                ]),
            new("b1-l7", "b1", LessonKind.Words, "Home & work",
                ["zhu", "zai", "nar", "{home}", "zuo", "gongzuo", "{occupation}"],
                ["shenme", "shi"],
                [
                    new("b1-l7-s1", ["wo", "zhu", "zai", "{home}", "."], "I live in {home}.", "I live at {home}."),
                    new("b1-l7-s2", ["wo", "shi", "{occupation}", "."], "I'm {occupation}."),
                ]),
            new("b1-l8", "b1", LessonKind.Phrases, "Where you live, what you do",
                [],
                ["zhu", "zai", "nar", "{home}", "zuo", "gongzuo", "{occupation}", "ye", "ne"],
                [
                    new("b1-l8-s1", ["ni", "zhu", "zai", "nar", "?"], "Where do you live?", "You live at where?"),
                    new("b1-l8-s2", ["wo", "zhu", "zai", "{home}", "."], "I live in {home}.", "I live at {home}."),
                    new("b1-l8-s3", ["ni", "zuo", "shenme", "gongzuo", "?"], "What do you do for work?", "You do what work?"),
                    new("b1-l8-s4", ["wo", "shi", "{occupation}", "."], "I'm {occupation}."),
                    new("b1-l8-s5", ["ni", "ye", "zhu", "zai", "{home}", "ma", "?"], "Do you live in {home} too?", "You also live at {home} (question)?"),
                    new("b1-l8-s6", ["wo", "shi", "{occupation}", ",", "ni", "ne", "?"], "I'm {occupation}, and you?"),
                ]),
            new("b1-l9", "b1", LessonKind.Words, "What you like",
                ["xihuan", "{hobby1}", "{hobby2}", "{hobby3}"],
                ["wo", "ni", "shenme"],
                [
                    new("b1-l9-s1", ["wo", "xihuan", "{hobby1}", "."], "I like {hobby1}."),
                ]),
            new("b1-l10", "b1", LessonKind.Phrases, "Your hobbies",
                ["{dislike}"],
                ["xihuan", "{hobby1}", "{hobby2}", "{hobby3}", "ye", "hen", "bu", "ma", "{occupation}"],
                [
                    new("b1-l10-s1", ["ni", "xihuan", "shenme", "?"], "What do you like?", "You like what?"),
                    new("b1-l10-s2", ["wo", "xihuan", "{hobby1}", "."], "I like {hobby1}."),
                    new("b1-l10-s3", ["wo", "ye", "xihuan", "{hobby2}", "."], "I also like {hobby2}."),
                    new("b1-l10-s4", ["wo", "shi", "{occupation}", ",", "wo", "hen", "xihuan", "{hobby1}", "."], "I'm {occupation}, and I really like {hobby1}."),
                    new("b1-l10-s5", ["ni", "xihuan", "{hobby2}", "ma", "?"], "Do you like {hobby2}?"),
                    new("b1-l10-s6", ["wo", "bu", "xihuan", "{dislike}", "."], "I don't like {dislike}.", "I not like {dislike}. (bù stays bù before a 3rd tone)"),
                ]),
            new("b1-l11", "b1", LessonKind.Review, "Introduce yourself!",
                [],
                ["jiao", "mingzi", "{nationality}", "{home}", "{occupation}", "xihuan", "{hobby1}", "{hobby2}", "gaoxing", "renshi"],
                [
                    new("b1-l11-s1", ["ni", "hao", "!", "wo", "jiao", "{name}", "."], "Hi! I'm {name}."),
                    new("b1-l11-s2", ["wo", "shi", "{nationality}", ",", "wo", "zhu", "zai", "{home}", "."], "I'm {nationality}, I live in {home}."),
                    new("b1-l11-s3", ["wo", "shi", "{occupation}", "."], "I'm {occupation}."),
                    new("b1-l11-s4", ["wo", "xihuan", "{hobby1}", ",", "ye", "xihuan", "{hobby2}", "."], "I like {hobby1}, and I also like {hobby2}."),
                    new("b1-l11-s5", ["hen", "gaoxing", "renshi", "ni", "!"], "Nice to meet you!"),
                    new("b1-l11-s6", ["ni", "ne", "?", "ni", "jiao", "shenme", "mingzi", "?"], "And you? What's your name?"),
                ],
                IsIntroSummary: true,
                Dialogues:
                [
                    new("b1-d1", "Měi", "👩🏻", "Meet Měi",
                    [
                        new("partner", null, new("b1-d1-t1", ["ni", "hao", "!", "ni", "jiao", "shenme", "mingzi", "?"], "Hi! What's your name?")),
                        new("user", "Say hi and tell Měi your name.", new("b1-d1-t2", ["ni", "hao", ",", "wo", "jiao", "{name}", "."], "Hi, I'm {name}.")),
                        new("partner", null, new("b1-d1-t3", ["hen", "gaoxing", "renshi", "ni", "!"], "Nice to meet you!")),
                        new("user", "Ask Měi how she is doing.", new("b1-d1-t4", ["ni", "hao", "ma", "?"], "How are you?")),
                        new("partner", null, new("b1-d1-t5", ["wo", "hen", "hao", ",", "xiexie", "!"], "I'm good, thank you!")),
                    ]),
                ]),
        ]);

    public static readonly BlockDefinition Block2 = new(
        Id: "b2",
        Title: "Numbers, age & birthday",
        Emoji: "🔢",
        Description: "Count from 1 to 99, then say your own age and birthday — combined with your introduction.",
        Lessons:
        [
            new("b2-l1", "b2", LessonKind.Words, "Numbers 1–5",
                ["yi", "er", "san", "si", "wu"],
                [],
                [
                    new("b2-l1-s1", ["yi", ",", "er", ",", "san", "."], "One, two, three."),
                    new("b2-l1-s2", ["san", ",", "si", ",", "wu", "."], "Three, four, five."),
                ]),
            new("b2-l2", "b2", LessonKind.Words, "Numbers 6–10",
                ["liu", "qi", "ba", "jiu", "shi10"],
                ["yi", "er", "san", "si", "wu"],
                [
                    new("b2-l2-s1", ["liu", ",", "qi", ",", "ba", "."], "Six, seven, eight."),
                    new("b2-l2-s2", ["ba", ",", "jiu", ",", "shi10", "."], "Eight, nine, ten."),
                ]),
            new("b2-l3", "b2", LessonKind.Words, "Tens & your age",
                ["shiyi", "ershi", "{age}"],
                ["yi", "er", "san", "si", "wu", "shi10"],
                [
                    new("b2-l3-s1", ["shi10", ",", "shiyi", "."], "Ten, eleven."),
                    new("b2-l3-s2", ["ershi", ",", "{age}", "."], "Twenty, {age}."),
                ]),
            new("b2-l4", "b2", LessonKind.Words, "Talking about age",
                ["duo", "da", "sui", "jinnian"],
                ["{age}", "wo", "ni"],
                [
                    new("b2-l4-s1", ["wo", "{age}", "sui", "."], "I'm {age} years old.", "I {age} years-old."),
                ]),
            new("b2-l5", "b2", LessonKind.Phrases, "How old are you?",
                [],
                ["duo", "da", "sui", "jinnian", "{age}", "jiao", "{name}", "ne"],
                [
                    new("b2-l5-s1", ["ni", "duo", "da", "?"], "How old are you?", "You how big/old?"),
                    new("b2-l5-s2", ["wo", "jinnian", "{age}", "sui", "."], "I'm {age} years old this year.", "I this-year {age} years-old."),
                    new("b2-l5-s3", ["ni", "hao", "!", "wo", "jiao", "{name}", ",", "wo", "{age}", "sui", "."], "Hi! I'm {name}, I'm {age} years old."),
                    new("b2-l5-s4", ["wo", "{age}", "sui", ",", "ni", "ne", "?"], "I'm {age} years old, and you?"),
                ]),
            new("b2-l6", "b2", LessonKind.Words, "Months & days",
                ["yue", "hao_day", "ji", "{birthMonth}", "{birthDay}"],
                ["yi", "er", "san", "si", "shi10"],
                [
                    new("b2-l6-s1", ["{birthMonth}", ",", "{birthDay}", "."], "{birthMonth}, {birthDay}."),
                ]),
            new("b2-l7", "b2", LessonKind.Words, "Your birthday",
                ["shengri", "jintian", "{birthday}"],
                ["wo", "de", "shi", "yue", "hao_day", "ji"],
                [
                    new("b2-l7-s1", ["wo", "de", "shengri", "shi", "{birthday}", "."], "My birthday is {birthday}."),
                    new("b2-l7-s2", ["jintian", "shi", "wo", "de", "shengri", "!"], "Today is my birthday!"),
                ]),
            new("b2-l8", "b2", LessonKind.Review, "Your age & birthday!",
                [],
                ["jinnian", "sui", "shengri", "jintian", "ji", "yue", "hao_day", "{age}", "{birthday}"],
                [
                    new("b2-l8-s1", ["ni", "de", "shengri", "shi", "ji", "yue", "ji", "hao_day", "?"], "When is your birthday?", "Your birthday is which month which day?"),
                    new("b2-l8-s2", ["wo", "de", "shengri", "shi", "{birthday}", "."], "My birthday is {birthday}."),
                    new("b2-l8-s3", ["ni", "hao", "!", "wo", "jiao", "{name}", ",", "wo", "jinnian", "{age}", "sui", "."], "Hi! I'm {name}, I'm {age} years old this year."),
                    new("b2-l8-s4", ["wo", "shi", "{nationality}", ",", "wo", "de", "shengri", "shi", "{birthday}", "."], "I'm {nationality}, and my birthday is {birthday}."),
                    new("b2-l8-s5", ["jintian", "shi", "wo", "de", "shengri", "!"], "Today is my birthday!"),
                ],
                Dialogues:
                [
                    new("b2-d1", "Měi", "👩🏻", "Age & birthday with Měi",
                    [
                        new("partner", null, new("b2-d1-t1", ["ni", "hao", "!", "ni", "duo", "da", "?"], "Hi! How old are you?")),
                        new("user", "Tell Měi your age and ask back.", new("b2-d1-t2", ["wo", "{age}", "sui", ",", "ni", "ne", "?"], "I'm {age} years old, and you?")),
                        new("partner", null, new("b2-d1-t3", ["ni", "de", "shengri", "shi", "ji", "yue", "ji", "hao_day", "?"], "When is your birthday?")),
                        new("user", "Tell Měi your birthday.", new("b2-d1-t4", ["wo", "de", "shengri", "shi", "{birthday}", "."], "My birthday is {birthday}.")),
                    ]),
                ]),
        ]);

    public static readonly BlockDefinition Block3 = new(
        Id: "b3",
        Title: "Ordering food & drinks",
        Emoji: "🍜",
        Description: "Order coffee, tea, noodles and steamed buns, use measure words, and ask for the bill.",
        Lessons:
        [
            new("b3-l1", "b3", LessonKind.Words, "Drinks & ordering",
                ["yao", "he", "bei", "shui", "cha", "kafei"],
                ["wo", "yi"],
                [
                    new("b3-l1-s1", ["wo", "yao", "yi", "bei", "kafei", "."], "I want a cup of coffee.", "I want one cup coffee."),
                    new("b3-l1-s2", ["wo", "yao", "yi", "bei", "cha", "."], "I want a cup of tea.", "I want one cup tea."),
                ]),
            new("b3-l2", "b3", LessonKind.Phrases, "Ordering a drink",
                ["haishi"],
                ["yao", "he", "bei", "shui", "cha", "kafei", "yi", "xiexie", "ma", "shenme"],
                [
                    new("b3-l2-s1", ["ni", "yao", "he", "shenme", "?"], "What would you like to drink?", "You want drink what?"),
                    new("b3-l2-s2", ["ni", "yao", "cha", "haishi", "kafei", "?"], "Do you want tea or coffee?"),
                    new("b3-l2-s3", ["wo", "yao", "yi", "bei", "shui", ",", "xiexie", "."], "I'd like a glass of water, thanks."),
                    new("b3-l2-s4", ["ni", "xihuan", "he", "kafei", "ma", "?"], "Do you like drinking coffee?"),
                ]),
            new("b3-l3", "b3", LessonKind.Words, "Food basics",
                ["chi", "mifan", "miantiao", "baozi", "ge", "liang"],
                ["wo", "yao", "yi"],
                [
                    new("b3-l3-s1", ["wo", "yao", "liang", "ge", "baozi", "."], "I want two steamed buns.", "I want two (measure) steamed buns."),
                    new("b3-l3-s2", ["wo", "xihuan", "chi", "miantiao", "."], "I like eating noodles."),
                ]),
            new("b3-l4", "b3", LessonKind.Phrases, "Ordering food",
                [],
                ["chi", "mifan", "miantiao", "baozi", "ge", "liang", "yao", "haishi", "bei", "cha"],
                [
                    new("b3-l4-s1", ["ni", "yao", "chi", "shenme", "?"], "What would you like to eat?", "You want eat what?"),
                    new("b3-l4-s2", ["ni", "yao", "mifan", "haishi", "miantiao", "?"], "Do you want rice or noodles?"),
                    new("b3-l4-s3", ["wo", "yao", "liang", "ge", "baozi", ",", "xiexie", "."], "I'd like two steamed buns, thanks."),
                    new("b3-l4-s4", ["wo", "yao", "liang", "bei", "cha", "."], "I want two cups of tea."),
                ],
                Dialogues:
                [
                    new("b3-d1", "Waiter", "🧑‍🍳", "Order at a café",
                    [
                        new("partner", null, new("b3-d1-t1", ["ni", "hao", "!", "ni", "yao", "he", "shenme", "?"], "Hello! What would you like to drink?")),
                        new("user", "Order one cup of coffee.", new("b3-d1-t2", ["wo", "yao", "yi", "bei", "kafei", "."], "I want a cup of coffee.")),
                        new("partner", null, new("b3-d1-t3", ["ni", "yao", "chi", "shenme", "?"], "What would you like to eat?")),
                        new("user", "Order two steamed buns and say thanks.", new("b3-d1-t4", ["wo", "yao", "liang", "ge", "baozi", ",", "xiexie", "."], "I'd like two steamed buns, thanks.")),
                    ]),
                ]),
            new("b3-l5", "b3", LessonKind.Words, "Paying & prices",
                ["duoshao", "qian", "kuai", "maidan", "qingwen"],
                ["shi10", "ershi", "xiexie"],
                [
                    new("b3-l5-s1", ["qingwen", ",", "duoshao", "qian", "?"], "Excuse me, how much is it?", "Excuse-me, how-much money?"),
                    new("b3-l5-s2", ["ershi", "kuai", "."], "Twenty yuan."),
                ]),
            new("b3-l6", "b3", LessonKind.Review, "At the restaurant!",
                [],
                ["yao", "he", "chi", "bei", "ge", "liang", "duoshao", "qian", "kuai", "maidan", "qingwen"],
                [
                    new("b3-l6-s1", ["ni", "hao", ",", "wo", "yao", "yi", "bei", "kafei", "."], "Hi, I'd like a cup of coffee."),
                    new("b3-l6-s2", ["wo", "yao", "liang", "ge", "baozi", "."], "I'd like two steamed buns."),
                    new("b3-l6-s3", ["qingwen", ",", "duoshao", "qian", "?"], "Excuse me, how much is it?"),
                    new("b3-l6-s4", ["qingwen", ",", "maidan", "!"], "Excuse me, check please!"),
                ],
                Dialogues:
                [
                    new("b3-d2", "Waiter", "🍜", "Order & pay",
                    [
                        new("partner", null, new("b3-d2-t1", ["ni", "hao", "!", "ni", "yao", "cha", "haishi", "kafei", "?"], "Hi! Do you want tea or coffee?")),
                        new("user", "Order one cup of tea.", new("b3-d2-t2", ["wo", "yao", "yi", "bei", "cha", "."], "I want a cup of tea.")),
                        new("partner", null, new("b3-d2-t3", ["hao", "!"], "OK!")),
                        new("user", "Excuse yourself and ask how much it is.", new("b3-d2-t4", ["qingwen", ",", "duoshao", "qian", "?"], "Excuse me, how much is it?")),
                        new("partner", null, new("b3-d2-t5", ["shi10", "kuai", "."], "Ten yuan.")),
                        new("user", "Say thank you and goodbye.", new("b3-d2-t6", ["xiexie", ",", "zaijian", "!"], "Thanks, goodbye!")),
                    ]),
                ]),
        ]);

    public static readonly IReadOnlyList<BlockDefinition> Blocks =
    [
        Block1,
        Block2,
        Block3,
        new("b4", "Time & daily plans", "🕒", "Tell time, talk about today and tomorrow, and say where you're going.", [], ComingSoon: true),
        new("b5", "Asking for directions", "🧭", "Find your way around.", [], ComingSoon: true,
            TeaserFactory: (p, _) => string.IsNullOrWhiteSpace(p.City)
                ? "Find your way around a city."
                : $"Find your way around — starting with {p.City}."),
        new("b6", "Describing yourself & people", "🪞", "Talk about feelings, personality, family and friends.", [], ComingSoon: true),
        new("b7", "Describing objects & shopping", "🎒", "Colours, sizes, prices and everyday things around you.", [], ComingSoon: true),
        new("b8", "Past & life experiences", "🕰️", "Talk about yesterday, what you've done and places you've been.", [], ComingSoon: true),
        new("b9", "Making plans & invitations", "📅", "Invite friends for coffee, make plans and respond politely.", [], ComingSoon: true),
        new("b10", "Weather, feelings & survival", "🌦️", "Talk about the weather, how you feel and ask people to slow down.", [], ComingSoon: true),
        new("b11", "Expanding your vocabulary", "🌱", "Deeper vocabulary built around your hobbies, work and interests.", [], ComingSoon: true),
    ];

    public static readonly IReadOnlyList<LessonDefinition> Lessons =
        Blocks.SelectMany(b => b.Lessons).ToList();

    private static readonly Dictionary<string, int> LessonIndexMap =
        Lessons.Select((l, i) => (l.Id, i)).ToDictionary(x => x.Id, x => x.i);

    private static readonly Dictionary<string, SentenceTemplate> SentenceMap =
        Lessons.SelectMany(l => l.Sentences).ToDictionary(s => s.Id);

    public static int FindLessonIndex(string lessonId) =>
        LessonIndexMap.TryGetValue(lessonId, out var idx) ? idx : -1;

    public static LessonDefinition? FindLesson(string lessonId) =>
        FindLessonIndex(lessonId) is >= 0 and var idx ? Lessons[idx] : null;

    public static SentenceTemplate? FindSentence(string sentenceId) =>
        SentenceMap.TryGetValue(sentenceId, out var s) ? s : null;
}
