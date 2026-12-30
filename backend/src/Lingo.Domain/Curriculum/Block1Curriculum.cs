using Lingo.Domain.Learner;

namespace Lingo.Domain.Curriculum;

public enum LessonKind
{
    Words,
    Phrases,
    Practice,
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

public sealed record LessonTip(
    string Title,
    string Body,
    string? Example = null);

public sealed record FillBlankTemplate(
    string Id,
    string PromptBefore,
    string PromptAfter,
    string BlankAnswer,
    string Cue,
    string English,
    IReadOnlyList<string> Distractors,
    string? Note = null);

public sealed record LessonDefinition(
    string Id,
    string BlockId,
    LessonKind Kind,
    string Title,
    IReadOnlyList<string> NewWords,
    IReadOnlyList<string> ReviewWords,
    IReadOnlyList<SentenceTemplate> Sentences,
    bool IsIntroSummary = false,
    IReadOnlyList<DialogueTemplate>? Dialogues = null,
    IReadOnlyList<LessonTip>? Tips = null,
    IReadOnlyList<FillBlankTemplate>? FillBlanks = null)
{
    public string CourseId => CourseIds.CourseForLesson(Id);
    public int TotalParts => Kind is LessonKind.Words or LessonKind.Phrases ? 3 : 2;
}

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
                ],
                Tips:
                [
                    new(
                        "Two 3rd tones in a row",
                        "When two 3rd-tone syllables appear back-to-back, the first one rises like a 2nd tone so it's easier to say — even though it's still written with a 3rd tone.",
                        "nǐ hǎo sounds like \"ní hǎo\""),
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
                ],
                Tips:
                [
                    new(
                        "Why \"hěn\" is in \"wǒ hěn hǎo\"",
                        "Literally hěn means \"very\", but Mandarin never uses \"am/is\" (shì) before adjectives. Instead, hěn acts as a natural linker — so unstressed \"wǒ hěn hǎo\" simply means \"I'm good\", not \"I'm VERY good\"!",
                        "wǒ hěn hǎo = I'm good (never \"wǒ shì hǎo\")"),
                    new(
                        "Yes/no questions with \"ma\"",
                        "To turn any statement into a yes/no question, just add the neutral-tone word ma at the end — no word-order changes needed.",
                        "nǐ hǎo → nǐ hǎo ma? (How are you?)"),
                ]),
            new("b1-l2p", "b1", LessonKind.Practice, "Greetings in context",
                [],
                ["ni", "wo", "hao", "hen", "xiexie", "zaijian", "ma"],
                [
                    new("b1-l2p-s1", ["ni", "hao", "!", "wo", "hen", "hao", "."], "Hello! I'm good."),
                    new("b1-l2p-s2", ["ni", "hao", "ma", "?", "wo", "hen", "hao", "!"], "How are you? I'm good!"),
                    new("b1-l2p-s3", ["xiexie", ",", "wo", "hen", "hao", "!"], "Thank you, I'm good!"),
                ],
                Tips:
                [
                    new(
                        "\"xièxie\" vs. \"xièxie nǐ\"",
                        "In everyday Mandarin, standalone \"xièxie\" is the standard way to say thank you. You can add \"nǐ\" (xièxie nǐ) for extra warmth — or when thanking someone for doing something specific (like \"xièxie nǐ bāng wǒ\" = thank you for helping me). In Lingo, standalone \"thank you / thanks\" always uses \"xièxie\".",
                        "xièxie! (Thank you!) · xièxie nǐ + action (Thank you for ...ing)"),
                ],
                Dialogues:
                [
                    new("b1-l2p-d1", "Měi", "👩🏻", "Quick hello with Měi",
                    [
                        new("partner", null, new("b1-l2p-d1-t1", ["ni", "hao", "!", "ni", "hao", "ma", "?"], "Hello! How are you?")),
                        new("user", "Say you're good and thank Měi.", new("b1-l2p-d1-t2", ["wo", "hen", "hao", ",", "xiexie", "!"], "I'm good, thank you!")),
                        new("partner", null, new("b1-l2p-d1-t3", ["hao", ",", "zaijian", "!"], "OK, goodbye!")),
                        new("user", "Say thank you, goodbye!", new("b1-l2p-d1-t4", ["xiexie", ",", "zaijian", "!"], "Thanks, goodbye!")),
                    ]),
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
                ],
                Tips:
                [
                    new(
                        "\"shì\" vs \"hěn\"",
                        "Use shì (am/is/are) only to connect two nouns (like \"my name = ...\"). Before adjectives like good or happy, use hěn instead.",
                        "wǒ de míngzi shì ... (noun = noun) · hěn gāoxìng (adjective)"),
                    new(
                        "Bouncing questions back with \"ne\"",
                        "Add ne after a person or topic to ask \"and ...? / what about ...?\" without repeating the whole question.",
                        "nǐ ne? = And you?"),
                ]),
            new("b1-l4p", "b1", LessonKind.Practice, "Names & meeting people",
                [],
                ["jiao", "shenme", "mingzi", "shi", "de", "ne", "renshi", "gaoxing", "hen", "hao"],
                [
                    new("b1-l4p-s1", ["ni", "hao", ",", "ni", "jiao", "shenme", "mingzi", "?"], "Hi, what's your name?"),
                    new("b1-l4p-s2", ["wo", "de", "mingzi", "shi", "{name}", ",", "ni", "ne", "?"], "My name is {name}, and you?"),
                    new("b1-l4p-s3", ["wo", "hen", "gaoxing", "renshi", "ni", "!"], "I'm very glad to meet you!"),
                    new("b1-l4p-s4", ["hen", "gaoxing", "renshi", "ni", ",", "zaijian", "!"], "Nice to meet you, goodbye!"),
                ],
                Dialogues:
                [
                    new("b1-l4p-d1", "Měi", "👩🏻", "First impressions",
                    [
                        new("partner", null, new("b1-l4p-d1-t1", ["ni", "hao", "!", "ni", "jiao", "shenme", "mingzi", "?"], "Hi! What's your name?")),
                        new("user", "Say your name and ask back with \"nǐ ne?\".", new("b1-l4p-d1-t2", ["wo", "jiao", "{name}", ",", "ni", "ne", "?"], "I'm {name}, and you?")),
                        new("partner", null, new("b1-l4p-d1-t3", ["hen", "gaoxing", "renshi", "ni", "!"], "Nice to meet you!")),
                        new("user", "Say you're glad to meet her too!", new("b1-l4p-d1-t4", ["wo", "hen", "gaoxing", "renshi", "ni", "!"], "I'm very glad to meet you!")),
                    ]),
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
                ],
                Tips:
                [
                    new(
                        "\"bù\" shifts to \"bú\" before a 4th tone",
                        "Because both bù and shì are sharp 4th tones, bù rises to 2nd tone (bú) so \"bú shì\" flows smoothly.",
                        "wǒ bú shì ... = I'm not ..."),
                    new(
                        "\"yě\" (also) always goes before the verb",
                        "Unlike English \"too\" at the end of a sentence, Mandarin puts yě right before the verb.",
                        "wǒ yě shì ... = I'm also ..."),
                ]),
            new("b1-l6p", "b1", LessonKind.Practice, "Countries & nationalities",
                [],
                ["na", "guo", "ren", "{country}", "{nationality}", "{otherNationality}", "bu", "ye", "shi", "ma", "ne"],
                [
                    new("b1-l6p-s1", ["ni", "hao", ",", "ni", "shi", "na", "guo", "ren", "?"], "Hi, where are you from?"),
                    new("b1-l6p-s2", ["wo", BuSandhi, "shi", "{otherNationality}", ",", "wo", "shi", "{nationality}", "."], "I'm not {otherNationality}, I'm {nationality}."),
                    new("b1-l6p-s3", ["wo", "shi", "{nationality}", ",", "ni", "ne", "?"], "I'm {nationality}, and you?"),
                    new("b1-l6p-s4", ["ni", "ye", "shi", "{nationality}", "ma", "?"], "Are you {nationality} too?"),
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
                ],
                Tips:
                [
                    new(
                        "Question words stay in place",
                        "Mandarin never flips word order for questions. Put shénme (what) or nǎr (where) in the exact spot where the answer belongs.",
                        "nǐ zhù zài nǎr? → wǒ zhù zài ..."),
                ]),
            new("b1-l8p", "b1", LessonKind.Practice, "Home, city & work",
                [],
                ["zhu", "zai", "nar", "{home}", "zuo", "gongzuo", "{occupation}", "ye", "shi", "ma", "ne"],
                [
                    new("b1-l8p-s1", ["wo", "shi", "{nationality}", ",", "wo", "zhu", "zai", "{home}", "."], "I'm {nationality}, and I live in {home}."),
                    new("b1-l8p-s2", ["wo", "zhu", "zai", "{home}", ",", "ni", "ne", "?"], "I live in {home}, and you?"),
                    new("b1-l8p-s3", ["ni", "shi", "{occupation}", "ma", "?"], "Are you {occupation}?"),
                    new("b1-l8p-s4", ["wo", "ye", "shi", "{occupation}", "."], "I'm {occupation} too."),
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
            new("b1-l10p", "b1", LessonKind.Practice, "Talking about hobbies",
                [],
                ["xihuan", "{hobby1}", "{hobby2}", "{hobby3}", "{dislike}", "bu", "hen", "ye", "ma", "shenme"],
                [
                    new("b1-l10p-s1", ["wo", "hen", "xihuan", "{hobby1}", ",", "ni", "ne", "?"], "I really like {hobby1}, and you?"),
                    new("b1-l10p-s2", ["wo", "xihuan", "{hobby1}", ",", "ye", "xihuan", "{hobby2}", "."], "I like {hobby1}, and I also like {hobby2}."),
                    new("b1-l10p-s3", ["ni", "ye", "xihuan", "{hobby1}", "ma", "?"], "Do you like {hobby1} too?"),
                    new("b1-l10p-s4", ["wo", "bu", "xihuan", "{dislike}", ",", "wo", "xihuan", "{hobby1}", "."], "I don't like {dislike}, I like {hobby1}."),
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
                ],
                Tips:
                [
                    new(
                        "No \"shì\" when giving your age",
                        "Just say Subject + Number + suì — Mandarin skips \"am/is\" for age.",
                        "wǒ 25 suì = I'm 25 years old"),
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
            new("b2-l5p", "b2", LessonKind.Practice, "Age & introductions",
                [],
                ["duo", "da", "sui", "jinnian", "{age}", "{nationality}", "{home}", "ne", "jiao"],
                [
                    new("b2-l5p-s1", ["ni", "hao", ",", "ni", "jinnian", "duo", "da", "?"], "Hi, how old are you this year?"),
                    new("b2-l5p-s2", ["wo", "jinnian", "{age}", "sui", ",", "ni", "ne", "?"], "I'm {age} years old this year, and you?"),
                    new("b2-l5p-s3", ["wo", "shi", "{nationality}", ",", "wo", "{age}", "sui", "."], "I'm {nationality}, and I'm {age} years old."),
                    new("b2-l5p-s4", ["wo", "zhu", "zai", "{home}", ",", "jinnian", "{age}", "sui", "."], "I live in {home}, and I'm {age} years old this year."),
                ]),
            new("b2-l6", "b2", LessonKind.Words, "Months & days",
                ["yue", "hao_day", "ji", "{birthMonth}", "{birthDay}"],
                ["yi", "er", "san", "si", "shi10"],
                [
                    new("b2-l6-s1", ["{birthMonth}", ",", "{birthDay}", "."], "{birthMonth}, {birthDay}."),
                ],
                Tips:
                [
                    new(
                        "Big → small for Chinese dates",
                        "Mandarin always orders time from largest to smallest: Year → Month (yuè) → Day (hào).",
                        "sì yuè shíèr hào = April 12"),
                ]),
            new("b2-l7", "b2", LessonKind.Words, "Your birthday",
                ["shengri", "jintian", "{birthday}"],
                ["wo", "de", "shi", "yue", "hao_day", "ji"],
                [
                    new("b2-l7-s1", ["wo", "de", "shengri", "shi", "{birthday}", "."], "My birthday is {birthday}."),
                    new("b2-l7-s2", ["jintian", "shi", "wo", "de", "shengri", "!"], "Today is my birthday!"),
                ]),
            new("b2-l7p", "b2", LessonKind.Practice, "Dates & birthdays",
                [],
                ["yue", "hao_day", "ji", "shengri", "jintian", "{birthday}", "shi", "de", "hen", "gaoxing"],
                [
                    new("b2-l7p-s1", ["jintian", "ji", "yue", "ji", "hao_day", "?"], "What is today's date?", "Today which month which day?"),
                    new("b2-l7p-s2", ["ni", "de", "shengri", "shi", "ji", "yue", "ji", "hao_day", "?"], "When is your birthday?"),
                    new("b2-l7p-s3", ["wo", "de", "shengri", "shi", "{birthday}", ",", "ni", "ne", "?"], "My birthday is {birthday}, and you?"),
                    new("b2-l7p-s4", ["jintian", "shi", "wo", "de", "shengri", ",", "wo", "hen", "gaoxing", "!"], "Today is my birthday, I'm very happy!"),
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
                ],
                Tips:
                [
                    new(
                        "Measure words go between number & noun",
                        "In Mandarin you can't put a number directly before a noun — add a measure word like bēi (cup/glass) in between.",
                        "yī bēi kāfēi = one cup of coffee"),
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
            new("b3-l2p", "b3", LessonKind.Practice, "Café drinks drill",
                [],
                ["yao", "he", "bei", "shui", "cha", "kafei", "haishi", "yi", "xihuan", "bu", "xiexie"],
                [
                    new("b3-l2p-s1", ["ni", "xihuan", "he", "cha", "haishi", "kafei", "?"], "Do you like drinking tea or coffee?"),
                    new("b3-l2p-s2", ["wo", "bu", "xihuan", "kafei", ",", "wo", "yao", "yi", "bei", "cha", "."], "I don't like coffee, I want a cup of tea."),
                    new("b3-l2p-s3", ["wo", "hen", "xihuan", "he", "kafei", ",", "ni", "ne", "?"], "I really like drinking coffee, and you?"),
                    new("b3-l2p-s4", ["ni", "hao", ",", "wo", "yao", "yi", "bei", "shui", ",", "xiexie", "."], "Hi, I'd like a glass of water, thanks."),
                ]),
            new("b3-l3", "b3", LessonKind.Words, "Food basics",
                ["chi", "mifan", "miantiao", "baozi", "ge", "liang"],
                ["wo", "yao", "yi"],
                [
                    new("b3-l3-s1", ["wo", "yao", "liang", "ge", "baozi", "."], "I want two steamed buns.", "I want two (measure) steamed buns."),
                    new("b3-l3-s2", ["wo", "xihuan", "chi", "miantiao", "."], "I like eating noodles."),
                ],
                Tips:
                [
                    new(
                        "\"liǎng\" vs \"èr\" for two",
                        "Use èr when counting (1, 2, 3), but switch to liǎng before a measure word like gè or bēi.",
                        "liǎng gè bāozi = two steamed buns · liǎng bēi chá = two cups of tea"),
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
            new("b3-l4p", "b3", LessonKind.Practice, "Ordering food & drinks",
                [],
                ["chi", "mifan", "miantiao", "baozi", "ge", "liang", "yao", "haishi", "bei", "cha", "kafei", "xihuan"],
                [
                    new("b3-l4p-s1", ["ni", "xihuan", "chi", "mifan", "haishi", "miantiao", "?"], "Do you like eating rice or noodles?"),
                    new("b3-l4p-s2", ["wo", "yao", "yi", "ge", "baozi", ",", "yi", "bei", "kafei", "."], "I want one steamed bun and one cup of coffee."),
                    new("b3-l4p-s3", ["wo", "hen", "xihuan", "chi", "baozi", ",", "ni", "ne", "?"], "I really like eating steamed buns, and you?"),
                    new("b3-l4p-s4", ["wo", "bu", "chi", "mifan", ",", "wo", "yao", "miantiao", "."], "I don't eat rice, I want noodles."),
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

    public static readonly BlockDefinition Block4 = new(
        Id: "b4",
        Title: "Time & daily plans",
        Emoji: "🕒",
        Description: "Tell time, talk about morning, evening and tomorrow, and say where you're going.",
        Lessons:
        [
            new("b4-l1", "b4", LessonKind.Words, "Telling time",
                ["xianzai", "dian", "fen", "ban"],
                ["ji", "ba", "qi", "shi10"],
                [
                    new("b4-l1-s1", ["xianzai", "ji", "dian", "?"], "What time is it now?", "Now which o'clock?"),
                    new("b4-l1-s2", ["xianzai", "ba", "dian", "."], "It's 8 o'clock now."),
                ]),
            new("b4-l2", "b4", LessonKind.Phrases, "What time is it?",
                [],
                ["xianzai", "dian", "fen", "ban", "ji", "qingwen", "qi", "ba", "shi10", "ershi"],
                [
                    new("b4-l2-s1", ["qingwen", ",", "xianzai", "ji", "dian", "?"], "Excuse me, what time is it now?"),
                    new("b4-l2-s2", ["xianzai", "qi", "dian", "ban", "."], "It's 7:30 now.", "Now 7 o'clock half."),
                    new("b4-l2-s3", ["xianzai", "ba", "dian", "shi10", "fen", "."], "It's 8:10 now."),
                    new("b4-l2-s4", ["xianzai", "shi10", "dian", "ban", "."], "It's 10:30 now."),
                ]),
            new("b4-l2p", "b4", LessonKind.Practice, "Clock & times drill",
                [],
                ["xianzai", "dian", "fen", "ban", "ji", "qingwen", "qi", "ba", "jiu", "shi10", "ershi"],
                [
                    new("b4-l2p-s1", ["xianzai", "qi", "dian", "shi10", "fen", "."], "It's 7:10 now."),
                    new("b4-l2p-s2", ["xianzai", "ba", "dian", "ban", "."], "It's 8:30 now."),
                    new("b4-l2p-s3", ["xianzai", "jiu", "dian", "ershi", "fen", "."], "It's 9:20 now."),
                    new("b4-l2p-s4", ["qingwen", ",", "xianzai", "shi10", "dian", "ma", "?"], "Excuse me, is it 10 o'clock now?"),
                ]),
            new("b4-l3", "b4", LessonKind.Words, "Parts of the day",
                ["zaoshang", "zhongwu", "wanshang", "mingtian"],
                ["jintian", "hao", "he", "kafei"],
                [
                    new("b4-l3-s1", ["zaoshang", "hao", "!"], "Good morning!", "Morning good!"),
                    new("b4-l3-s2", ["zaoshang", "wo", "he", "kafei", "."], "In the morning I drink coffee."),
                ]),
            new("b4-l4", "b4", LessonKind.Words, "Going places",
                ["qu", "jia", "gongsi", "xuexiao"],
                ["mingtian", "jintian", "wo", "ni"],
                [
                    new("b4-l4-s1", ["wo", "qu", "gongsi", "."], "I'm going to the office."),
                    new("b4-l4-s2", ["mingtian", "wo", "qu", "xuexiao", "."], "Tomorrow I'm going to school."),
                ]),
            new("b4-l5", "b4", LessonKind.Phrases, "Your daily plans",
                [],
                ["zaoshang", "zhongwu", "wanshang", "mingtian", "qu", "jia", "gongsi", "xuexiao", "xihuan", "{hobby1}"],
                [
                    new("b4-l5-s1", ["zaoshang", "ba", "dian", "wo", "qu", "gongsi", "."], "At 8 in the morning I go to the office."),
                    new("b4-l5-s2", ["zhongwu", "wo", "chi", "miantiao", "."], "At noon I eat noodles."),
                    new("b4-l5-s3", ["wanshang", "wo", "xihuan", "{hobby1}", "."], "In the evening I like {hobby1}."),
                    new("b4-l5-s4", ["mingtian", "ni", "qu", "nar", "?"], "Where are you going tomorrow?"),
                ],
                Dialogues:
                [
                    new("b4-d1", "Měi", "👩🏻", "Morning chat with Měi",
                    [
                        new("partner", null, new("b4-d1-t1", ["zaoshang", "hao", "!", "xianzai", "ji", "dian", "?"], "Good morning! What time is it now?")),
                        new("user", "Say it is 8 o'clock now.", new("b4-d1-t2", ["xianzai", "ba", "dian", "."], "It's 8 o'clock now.")),
                        new("partner", null, new("b4-d1-t3", ["wanshang", "ni", "xihuan", "zuo", "shenme", "?"], "What do you like doing in the evening?")),
                        new("user", "Say that in the evening you like your first hobby.", new("b4-d1-t4", ["wanshang", "wo", "xihuan", "{hobby1}", "."], "In the evening I like {hobby1}.")),
                    ]),
                ]),
            new("b4-l5p", "b4", LessonKind.Practice, "Day-to-day routine",
                [],
                ["zaoshang", "zhongwu", "wanshang", "mingtian", "qu", "jia", "gongsi", "xuexiao", "he", "chi", "kafei", "mifan", "{hobby2}"],
                [
                    new("b4-l5p-s1", ["zaoshang", "qi", "dian", "ban", "wo", "he", "kafei", "."], "At 7:30 in the morning I drink coffee."),
                    new("b4-l5p-s2", ["zhongwu", "wo", "yao", "chi", "mifan", "."], "At noon I want to eat rice."),
                    new("b4-l5p-s3", ["mingtian", "zaoshang", "wo", "qu", "gongsi", "."], "Tomorrow morning I'm going to the office."),
                    new("b4-l5p-s4", ["wanshang", "wo", "qu", "jia", ",", "xihuan", "{hobby2}", "."], "In the evening I go home and like {hobby2}."),
                ]),
            new("b4-l6", "b4", LessonKind.Review, "Time & daily plans!",
                [],
                ["xianzai", "dian", "ban", "zaoshang", "zhongwu", "wanshang", "mingtian", "qu", "jia", "gongsi"],
                [
                    new("b4-l6-s1", ["zaoshang", "hao", "!", "xianzai", "qi", "dian", "ban", "."], "Good morning! It's 7:30 now."),
                    new("b4-l6-s2", ["zaoshang", "wo", "yao", "yi", "bei", "kafei", "."], "In the morning I want a cup of coffee."),
                    new("b4-l6-s3", ["mingtian", "wo", "qu", "gongsi", "."], "Tomorrow I'm going to the office."),
                    new("b4-l6-s4", ["wanshang", "wo", "qu", "jia", ",", "wo", "xihuan", "{hobby2}", "."], "In the evening I go home, and I like {hobby2}."),
                ],
                Dialogues:
                [
                    new("b4-d2", "Měi", "👩🏻", "Tomorrow's plan",
                    [
                        new("partner", null, new("b4-d2-t1", ["zaoshang", "hao", ",", "{name}", "!"], "Good morning, {name}!")),
                        new("user", "Say good morning and ask what time it is now.", new("b4-d2-t2", ["zaoshang", "hao", "!", "xianzai", "ji", "dian", "?"], "Good morning! What time is it now?")),
                        new("partner", null, new("b4-d2-t3", ["xianzai", "ba", "dian", "ban", ".", "mingtian", "ni", "qu", "nar", "?"], "It's 8:30 now. Where are you going tomorrow?")),
                        new("user", "Say tomorrow you're going to the office.", new("b4-d2-t4", ["mingtian", "wo", "qu", "gongsi", "."], "Tomorrow I'm going to the office.")),
                    ]),
                ]),
        ]);

    public static readonly BlockDefinition Block5 = new(
        Id: "b5",
        Title: "Asking for directions",
        Emoji: "🧭",
        Description: "Find stations, hotels and restaurants, understand left/right/straight, and ask how to get there.",
        Lessons:
        [
            new("b5-l1", "b5", LessonKind.Words, "Places in town",
                ["ditiezhan", "jichang", "jiudian", "canting", "xishoujian"],
                ["zai", "nar", "qingwen"],
                [
                    new("b5-l1-s1", ["qingwen", ",", "xishoujian", "zai", "nar", "?"], "Excuse me, where is the restroom?"),
                    new("b5-l1-s2", ["ditiezhan", "zai", "nar", "?"], "Where is the subway station?"),
                ]),
            new("b5-l2", "b5", LessonKind.Phrases, "Where is it?",
                [],
                ["ditiezhan", "jichang", "jiudian", "canting", "xishoujian", "zai", "nar", "qingwen", "qu", "yao"],
                [
                    new("b5-l2-s1", ["qingwen", ",", "ditiezhan", "zai", "nar", "?"], "Excuse me, where is the subway station?"),
                    new("b5-l2-s2", ["wo", "yao", "qu", "jiudian", "."], "I want to go to the hotel."),
                    new("b5-l2-s3", ["wanshang", "wo", "qu", "canting", "chi", "miantiao", "."], "In the evening I'm going to a restaurant to eat noodles."),
                    new("b5-l2-s4", ["mingtian", "wo", "qu", "jichang", "."], "Tomorrow I'm going to the airport."),
                ]),
            new("b5-l2p", "b5", LessonKind.Practice, "Places around town",
                [],
                ["ditiezhan", "jichang", "jiudian", "canting", "xishoujian", "zai", "nar", "qingwen", "qu", "yao"],
                [
                    new("b5-l2p-s1", ["qingwen", ",", "jiudian", "zai", "nar", "?"], "Excuse me, where is the hotel?"),
                    new("b5-l2p-s2", ["qingwen", ",", "canting", "zai", "nar", "?"], "Excuse me, where is the restaurant?"),
                    new("b5-l2p-s3", ["jintian", "wanshang", "wo", "yao", "qu", "canting", "."], "Tonight I want to go to a restaurant."),
                    new("b5-l2p-s4", ["mingtian", "zaoshang", "wo", "qu", "ditiezhan", "."], "Tomorrow morning I'm going to the subway station."),
                ]),
            new("b5-l3", "b5", LessonKind.Words, "Left, right & ahead",
                ["zuobian", "youbian", "qianmian", "wang", "zou"],
                ["zai", "jiudian", "canting"],
                [
                    new("b5-l3-s1", ["wang", "qianmian", "zou", "."], "Walk straight ahead.", "Toward front walk."),
                    new("b5-l3-s2", ["canting", "zai", "zuobian", "."], "The restaurant is on the left."),
                ]),
            new("b5-l4", "b5", LessonKind.Words, "Near, far & taxis",
                ["jin", "yuan", "zenme", "zuo_ride", "chuzuche"],
                ["hen", "bu", "qu", "jichang"],
                [
                    new("b5-l4-s1", ["jichang", "hen", "yuan", "."], "The airport is very far."),
                    new("b5-l4-s2", ["wo", "zuo_ride", "chuzuche", "qu", "jichang", "."], "I'm taking a taxi to the airport."),
                ]),
            new("b5-l5", "b5", LessonKind.Phrases, "Getting around",
                [],
                ["zuobian", "youbian", "qianmian", "wang", "zou", "jin", "yuan", "zenme", "zuo_ride", "chuzuche"],
                [
                    new("b5-l5-s1", ["qingwen", ",", "qu", "jiudian", "zenme", "zou", "?"], "Excuse me, how do I walk to the hotel?"),
                    new("b5-l5-s2", ["jiudian", "hen", "jin", ",", "zai", "youbian", "."], "The hotel is very close, on the right."),
                    new("b5-l5-s3", ["ditiezhan", "bu", "yuan", ",", "wang", "qianmian", "zou", "."], "The subway station isn't far, walk straight ahead."),
                    new("b5-l5-s4", ["jichang", "hen", "yuan", ",", "zuo_ride", "chuzuche", "qu", "."], "The airport is very far, take a taxi there."),
                ],
                Dialogues:
                [
                    new("b5-d1", "Local", "🧭", "Finding the subway",
                    [
                        new("partner", null, new("b5-d1-t1", ["ni", "hao", "!"], "Hello!")),
                        new("user", "Excuse yourself and ask where the subway station is.", new("b5-d1-t2", ["qingwen", ",", "ditiezhan", "zai", "nar", "?"], "Excuse me, where is the subway station?")),
                        new("partner", null, new("b5-d1-t3", ["bu", "yuan", "!", "wang", "qianmian", "zou", ",", "zai", "zuobian", "."], "Not far! Walk straight ahead, it's on the left.")),
                        new("user", "Say thank you and goodbye.", new("b5-d1-t4", ["xiexie", ",", "zaijian", "!"], "Thanks, goodbye!")),
                    ]),
                ]),
            new("b5-l5p", "b5", LessonKind.Practice, "Directions & taxis",
                [],
                ["zuobian", "youbian", "qianmian", "wang", "zou", "jin", "yuan", "zenme", "zuo_ride", "chuzuche", "bu", "hen"],
                [
                    new("b5-l5p-s1", ["qingwen", ",", "qu", "ditiezhan", "zenme", "zou", "?"], "Excuse me, how do I walk to the subway station?"),
                    new("b5-l5p-s2", ["xishoujian", "hen", "jin", ",", "zai", "zuobian", "."], "The restroom is very close, on the left."),
                    new("b5-l5p-s3", ["jiudian", "bu", "yuan", ",", "wang", "youbian", "zou", "."], "The hotel isn't far, walk to the right."),
                    new("b5-l5p-s4", ["wo", "yao", "zuo_ride", "chuzuche", "qu", "jiudian", "."], "I want to take a taxi to the hotel."),
                ]),
            new("b5-l6", "b5", LessonKind.Review, "Finding your way!",
                [],
                ["ditiezhan", "jichang", "jiudian", "canting", "xishoujian", "zuobian", "youbian", "qianmian", "jin", "yuan", "zenme", "zuo_ride", "chuzuche"],
                [
                    new("b5-l6-s1", ["qingwen", ",", "xishoujian", "zai", "nar", "?"], "Excuse me, where is the restroom?"),
                    new("b5-l6-s2", ["canting", "hen", "jin", ",", "wang", "youbian", "zou", "."], "The restaurant is very close, walk to the right."),
                    new("b5-l6-s3", ["mingtian", "zaoshang", "wo", "zuo_ride", "chuzuche", "qu", "jichang", "."], "Tomorrow morning I'm taking a taxi to the airport."),
                    new("b5-l6-s4", ["wo", "zhu", "zai", "{home}", ",", "wo", "yao", "qu", "jiudian", "."], "I live in {home}, and I want to go to the hotel."),
                ],
                Dialogues:
                [
                    new("b5-d2", "Local", "🗺️", "Asking for the hotel & airport",
                    [
                        new("partner", null, new("b5-d2-t1", ["ni", "hao", "!", "ni", "yao", "qu", "nar", "?"], "Hi! Where do you want to go?")),
                        new("user", "Say you want to go to the hotel and ask where it is.", new("b5-d2-t2", ["wo", "yao", "qu", "jiudian", ".", "jiudian", "zai", "nar", "?"], "I want to go to the hotel. Where is the hotel?")),
                        new("partner", null, new("b5-d2-t3", ["jiudian", "hen", "jin", ",", "wang", "qianmian", "zou", "."], "The hotel is very close, walk straight ahead.")),
                        new("user", "Say thanks and that tomorrow you're taking a taxi to the airport.", new("b5-d2-t4", ["xiexie", "!", "mingtian", "wo", "zuo_ride", "chuzuche", "qu", "jichang", "."], "Thanks! Tomorrow I'm taking a taxi to the airport.")),
                    ]),
                ]),
        ]);

    public static readonly IReadOnlyList<BlockDefinition> Blocks =
    [
        Block1,
        Block2,
        Block3,
        Block4,
        Block5,
        Blocks6To11.Block6,
        Blocks6To11.Block7,
        Blocks6To11.Block8,
        Blocks6To11.Block9,
        Blocks6To11.Block10,
        Blocks6To11.Block11,
    ];

    public static readonly IReadOnlyList<LessonDefinition> Lessons =
        Blocks.SelectMany(b => b.Lessons).ToList();

    public static IReadOnlyList<BlockDefinition> FrenchBlocks => FrenchCurriculum.Blocks;

    public static readonly IReadOnlyList<LessonDefinition> FrenchLessons =
        FrenchCurriculum.Blocks.SelectMany(b => b.Lessons).ToList();

    public static readonly IReadOnlyList<LessonDefinition> AllLessons =
        Lessons.Concat(FrenchLessons).ToList();

    private static readonly Dictionary<string, int> MandarinLessonIndexMap =
        Lessons.Select((l, i) => (l.Id, i)).ToDictionary(x => x.Id, x => x.i);

    private static readonly Dictionary<string, int> FrenchLessonIndexMap =
        FrenchLessons.Select((l, i) => (l.Id, i)).ToDictionary(x => x.Id, x => x.i);

    private static readonly Dictionary<string, LessonDefinition> AllLessonMap =
        AllLessons.ToDictionary(l => l.Id);

    private static readonly Dictionary<string, SentenceTemplate> SentenceMap =
        AllLessons.SelectMany(l => l.Sentences).ToDictionary(s => s.Id);

    public static IReadOnlyList<BlockDefinition> BlocksFor(string? course) =>
        CourseIds.Normalize(course) == CourseIds.French ? FrenchBlocks : Blocks;

    public static IReadOnlyList<LessonDefinition> LessonsFor(string? course) =>
        CourseIds.Normalize(course) == CourseIds.French ? FrenchLessons : Lessons;

    public static int FindLessonIndex(string lessonId) =>
        MandarinLessonIndexMap.TryGetValue(lessonId, out var idx) ? idx : -1;

    public static int FindCourseLessonIndex(string lessonId, out string courseId)
    {
        if (MandarinLessonIndexMap.TryGetValue(lessonId, out var zhIdx))
        {
            courseId = CourseIds.Mandarin;
            return zhIdx;
        }
        if (FrenchLessonIndexMap.TryGetValue(lessonId, out var frIdx))
        {
            courseId = CourseIds.French;
            return frIdx;
        }
        courseId = CourseIds.Mandarin;
        return -1;
    }

    public static LessonDefinition? FindLesson(string lessonId) =>
        AllLessonMap.TryGetValue(lessonId, out var l) ? l : null;

    public static SentenceTemplate? FindSentence(string sentenceId) =>
        SentenceMap.TryGetValue(sentenceId, out var s) ? s : null;
}
