namespace Lingo.Domain.Curriculum;

/// <summary>
/// Blocks 6 through 11: progressive complexity from adjectives & shopping to past tense,
/// multi-clause plans, survival Mandarin, and full connected personal reflections.
/// </summary>
public static class Blocks6To11
{
    public static readonly BlockDefinition Block6 = new(
        Id: "b6",
        Title: "Describing yourself & people",
        Emoji: "🪞",
        Description: "Talk about family, friends, feelings and personality using hěn, bù and tài ... le.",
        Lessons:
        [
            new("b6-l1", "b6", LessonKind.Words, "Family & friends",
                ["ta", "pengyou", "jiaren", "baba", "mama"],
                ["wo", "de", "shi"],
                [
                    new("b6-l1-s1", ["ta", "shi", "wo", "de", "pengyou", "."], "He/she is my friend."),
                    new("b6-l1-s2", ["wo", "hen", "xihuan", "wo", "de", "jiaren", "."], "I really love my family."),
                ]),
            new("b6-l2", "b6", LessonKind.Words, "Feelings & traits",
                ["mang", "lei", "kaixin", "gao", "youqu"],
                ["hen", "bu", "jintian", "ta"],
                [
                    new("b6-l2-s1", ["jintian", "wo", "hen", "mang", "."], "Today I'm very busy."),
                    new("b6-l2-s2", ["wo", "de", "pengyou", "hen", "youqu", "."], "My friend is very interesting."),
                ]),
            new("b6-l3", "b6", LessonKind.Words, "Emphasis: tài ... le",
                ["tai", "le"],
                ["hao", "mang", "lei", "kaixin"],
                [
                    new("b6-l3-s1", ["tai", "hao", "le", "!"], "Awesome! / That's great!", "Too good (le)!"),
                    new("b6-l3-s2", ["jintian", "wo", "tai", "lei", "le", "."], "Today I'm too tired."),
                ]),
            new("b6-l4", "b6", LessonKind.Phrases, "Describing people",
                [],
                ["ta", "pengyou", "jiaren", "baba", "mama", "mang", "lei", "kaixin", "gao", "youqu", "tai", "le"],
                [
                    new("b6-l4-s1", ["wo", "shi", "{occupation}", ",", "jintian", "wo", "hen", "mang", "."], "I'm {occupation}, today I'm very busy."),
                    new("b6-l4-s2", ["wo", "de", "baba", "hen", "gao", ",", "mama", "hen", "kaixin", "."], "My dad is very tall, and mom is very happy."),
                    new("b6-l4-s3", ["ta", "shi", "wo", "de", "pengyou", ",", "ta", "hen", "youqu", "."], "He/she is my friend, and very interesting."),
                    new("b6-l4-s4", ["jintian", "ni", "mang", "bu", "mang", "?"], "Are you busy today?", "Today you busy not busy?"),
                ],
                Dialogues:
                [
                    new("b6-d1", "Měi", "👩🏻", "Catching up with Měi",
                    [
                        new("partner", null, new("b6-d1-t1", ["ni", "hao", ",", "{name}", "!", "jintian", "ni", "mang", "ma", "?"], "Hi, {name}! Are you busy today?")),
                        new("user", "Say today you are very busy and a bit tired (too tired).", new("b6-d1-t2", ["jintian", "wo", "hen", "mang", ",", "tai", "lei", "le", "."], "Today I'm very busy, too tired.")),
                        new("partner", null, new("b6-d1-t3", ["wanshang", "ni", "qu", "jia", "ma", "?"], "Are you going home in the evening?")),
                        new("user", "Say yes, in the evening you go home and you're very happy.", new("b6-d1-t4", ["wanshang", "wo", "qu", "jia", ",", "wo", "hen", "kaixin", "."], "In the evening I go home, I'm very happy.")),
                    ]),
                ]),
            new("b6-l4p", "b6", LessonKind.Practice, "Family & feelings drill",
                [],
                ["ta", "pengyou", "jiaren", "baba", "mama", "mang", "lei", "kaixin", "gao", "youqu", "tai", "le"],
                [
                    new("b6-l4p-s1", ["wo", "de", "jiaren", "hen", "kaixin", "."], "My family is very happy."),
                    new("b6-l4p-s2", ["jintian", "ta", "bu", "mang", ",", "ta", "hen", "kaixin", "."], "Today he/she isn't busy, he/she is very happy."),
                    new("b6-l4p-s3", ["wo", "de", "baba", "hen", "youqu", ",", "mama", "ye", "hen", "youqu", "."], "My dad is very interesting, and mom is very interesting too."),
                    new("b6-l4p-s4", ["jintian", "gongzuo", "tai", "mang", "le", ",", "wo", "hen", "lei", "."], "Work is too busy today, I'm very tired."),
                ]),
            new("b6-l5", "b6", LessonKind.Review, "Talking about people!",
                [],
                ["ta", "pengyou", "jiaren", "baba", "mama", "mang", "lei", "kaixin", "gao", "youqu", "tai", "le"],
                [
                    new("b6-l5-s1", ["wo", "jiao", "{name}", ",", "jintian", "wo", "hen", "kaixin", "."], "I'm {name}, and today I'm very happy."),
                    new("b6-l5-s2", ["wo", "de", "pengyou", "ye", "xihuan", "{hobby1}", "."], "My friend also likes {hobby1}."),
                    new("b6-l5-s3", ["jintian", "wo", "bu", "mang", ",", "ye", "bu", "lei", "."], "Today I'm not busy, and not tired either."),
                    new("b6-l5-s4", ["renshi", "ni", "tai", "hao", "le", "!"], "It's so great to meet you!"),
                ],
                Dialogues:
                [
                    new("b6-d2", "Měi", "👩🏻", "Talking about your friend",
                    [
                        new("partner", null, new("b6-d2-t1", ["ta", "shi", "ni", "de", "pengyou", "ma", "?"], "Is he/she your friend?")),
                        new("user", "Say yes, he/she is your friend and is very interesting.", new("b6-d2-t2", ["ta", "shi", "wo", "de", "pengyou", ",", "ta", "hen", "youqu", "."], "He/she is my friend, and very interesting.")),
                        new("partner", null, new("b6-d2-t3", ["ta", "ye", "zhu", "zai", "{home}", "ma", "?"], "Does he/she also live in {home}?")),
                        new("user", "Say he/she also lives in {home} and likes your first hobby.", new("b6-d2-t4", ["ta", "ye", "zhu", "zai", "{home}", ",", "ye", "xihuan", "{hobby1}", "."], "He/she also lives in {home}, and also likes {hobby1}.")),
                    ]),
                ]),
        ]);

    public static readonly BlockDefinition Block7 = new(
        Id: "b7",
        Title: "Describing objects & shopping",
        Emoji: "🎒",
        Description: "Point out things (this/that), describe sizes and colours, and negotiate prices.",
        Lessons:
        [
            new("b7-l1", "b7", LessonKind.Words, "This, that, big & new",
                ["zhege", "nage", "xiao", "xin", "you"],
                ["da", "hen", "wo"],
                [
                    new("b7-l1-s1", ["zhege", "hen", "da", ",", "nage", "hen", "xiao", "."], "This one is very big, that one is very small."),
                    new("b7-l1-s2", ["zhege", "hen", "xin", "."], "This one is very new."),
                ]),
            new("b7-l2", "b7", LessonKind.Words, "Colours",
                ["hongse", "lanse", "heise", "baise"],
                ["zhege", "nage", "xihuan", "shi"],
                [
                    new("b7-l2-s1", ["wo", "xihuan", "lanse", "."], "I like blue."),
                    new("b7-l2-s2", ["zhege", "shi", "heise", ",", "nage", "shi", "baise", "."], "This one is black, that one is white."),
                ]),
            new("b7-l3", "b7", LessonKind.Words, "Shopping & prices",
                ["mai", "gui", "pianyi", "yidian"],
                ["tai", "le", "duoshao", "qian", "you"],
                [
                    new("b7-l3-s1", ["zhege", "tai", "gui", "le", "!"], "This one is too expensive!"),
                    new("b7-l3-s2", ["you", "pianyi", "yidian", "de", "ma", "?"], "Do you have a slightly cheaper one?", "Have cheap a-bit (one) question?"),
                ]),
            new("b7-l4", "b7", LessonKind.Phrases, "At the shop",
                [],
                ["zhege", "nage", "xiao", "xin", "you", "hongse", "lanse", "heise", "baise", "mai", "gui", "pianyi", "yidian"],
                [
                    new("b7-l4-s1", ["qingwen", ",", "zhege", "duoshao", "qian", "?"], "Excuse me, how much is this one?"),
                    new("b7-l4-s2", ["wo", "yao", "mai", "nage", "heise", "de", "."], "I want to buy that black one."),
                    new("b7-l4-s3", ["zhege", "tai", "da", "le", ",", "you", "xiao", "yidian", "de", "ma", "?"], "This is too big, do you have a smaller one?"),
                    new("b7-l4-s4", ["nage", "lanse", "de", "hen", "pianyi", "."], "That blue one is very cheap."),
                ],
                Dialogues:
                [
                    new("b7-d1", "Shopkeeper", "🛍️", "Asking about prices",
                    [
                        new("partner", null, new("b7-d1-t1", ["ni", "hao", "!", "ni", "yao", "mai", "shenme", "?"], "Hi! What would you like to buy?")),
                        new("user", "Ask how much this red one is.", new("b7-d1-t2", ["qingwen", ",", "zhege", "hongse", "de", "duoshao", "qian", "?"], "Excuse me, how much is this red one?")),
                        new("partner", null, new("b7-d1-t3", ["ershi", "kuai", "."], "Twenty yuan.")),
                        new("user", "Say it's too expensive and ask if there's a cheaper one.", new("b7-d1-t4", ["tai", "gui", "le", ",", "you", "pianyi", "yidian", "de", "ma", "?"], "Too expensive, do you have a cheaper one?")),
                    ]),
                ]),
            new("b7-l4p", "b7", LessonKind.Practice, "Colours, sizes & bargaining",
                [],
                ["zhege", "nage", "xiao", "xin", "you", "hongse", "lanse", "heise", "baise", "mai", "gui", "pianyi", "yidian"],
                [
                    new("b7-l4p-s1", ["zhege", "hongse", "de", "hen", "xin", "."], "This red one is very new."),
                    new("b7-l4p-s2", ["nage", "heise", "de", "tai", "xiao", "le", "."], "That black one is too small."),
                    new("b7-l4p-s3", ["qingwen", ",", "you", "baise", "de", "ma", "?"], "Excuse me, do you have a white one?"),
                    new("b7-l4p-s4", ["zhege", "hen", "pianyi", ",", "wo", "yao", "mai", "liang", "ge", "."], "This one is very cheap, I want to buy two."),
                ]),
            new("b7-l5", "b7", LessonKind.Review, "Shopping in Mandarin!",
                [],
                ["zhege", "nage", "xiao", "xin", "you", "hongse", "lanse", "heise", "baise", "mai", "gui", "pianyi", "yidian"],
                [
                    new("b7-l5-s1", ["wo", "yao", "mai", "zhege", "xin", "de", "."], "I want to buy this new one."),
                    new("b7-l5-s2", ["zhege", "baise", "de", "hen", "hao", ",", "ye", "hen", "pianyi", "."], "This white one is very good, and very cheap too."),
                    new("b7-l5-s3", ["ni", "xihuan", "heise", "haishi", "lanse", "?"], "Do you like black or blue?"),
                    new("b7-l5-s4", ["tai", "hao", "le", ",", "wo", "mai", "zhege", "!"], "Awesome, I'll buy this one!"),
                ],
                Dialogues:
                [
                    new("b7-d2", "Shopkeeper", "🎒", "Picking size & colour",
                    [
                        new("partner", null, new("b7-d2-t1", ["ni", "xihuan", "heise", "haishi", "lanse", "?"], "Do you like black or blue?")),
                        new("user", "Say you like blue, and ask if they have a smaller one.", new("b7-d2-t2", ["wo", "xihuan", "lanse", ",", "you", "xiao", "yidian", "de", "ma", "?"], "I like blue, do you have a smaller one?")),
                        new("partner", null, new("b7-d2-t3", ["you", "!", "zhege", "shi10", "kuai", "."], "Yes! This one is 10 yuan.")),
                        new("user", "Say awesome, you'll buy this one, thanks!", new("b7-d2-t4", ["tai", "hao", "le", ",", "wo", "mai", "zhege", ",", "xiexie", "!"], "Awesome, I'll buy this one, thanks!")),
                    ]),
                ]),
        ]);

    public static readonly BlockDefinition Block8 = new(
        Id: "b8",
        Title: "Past & life experiences",
        Emoji: "🕰️",
        Description: "Talk about yesterday, last year, completed actions (le) and places you've been (guò).",
        Lessons:
        [
            new("b8-l1", "b8", LessonKind.Words, "Yesterday & completed actions",
                ["zuotian", "qunian", "yijing", "meiyou"],
                ["le", "qu", "chi", "mai"],
                [
                    new("b8-l1-s1", ["zuotian", "wo", "qu", "le", "canting", "."], "Yesterday I went to a restaurant.", "Yesterday I go (completed) restaurant."),
                    new("b8-l1-s2", ["wo", "yijing", "chi", "le", "."], "I already ate."),
                ]),
            new("b8-l2", "b8", LessonKind.Words, "Experiences: guò",
                ["guo_exp", "zhongguo"],
                ["qu", "chi", "meiyou", "{country}"],
                [
                    new("b8-l2-s1", ["ni", "qu", "guo_exp", "zhongguo", "ma", "?"], "Have you ever been to China?", "You go (ever) China?"),
                    new("b8-l2-s2", ["wo", "meiyou", "qu", "guo_exp", "zhongguo", "."], "I haven't been to China."),
                ]),
            new("b8-l3", "b8", LessonKind.Phrases, "Talking about the past",
                [],
                ["zuotian", "qunian", "yijing", "meiyou", "guo_exp", "zhongguo", "le", "qu", "chi", "he", "mai"],
                [
                    new("b8-l3-s1", ["zuotian", "wanshang", "wo", "chi", "le", "miantiao", "."], "Yesterday evening I ate noodles."),
                    new("b8-l3-s2", ["zuotian", "wo", "meiyou", "qu", "gongsi", "."], "Yesterday I didn't go to the office."),
                    new("b8-l3-s3", ["ni", "chi", "guo_exp", "baozi", "ma", "?"], "Have you ever eaten steamed buns?"),
                    new("b8-l3-s4", ["qunian", "wo", "qu", "le", "{country}", "."], "Last year I went to {country}."),
                ],
                Dialogues:
                [
                    new("b8-d1", "Měi", "👩🏻", "What did you do yesterday?",
                    [
                        new("partner", null, new("b8-d1-t1", ["zuotian", "wanshang", "ni", "qu", "nar", "le", "?"], "Where did you go yesterday evening?")),
                        new("user", "Say yesterday evening you went to a restaurant and ate noodles.", new("b8-d1-t2", ["zuotian", "wanshang", "wo", "qu", "le", "canting", ",", "chi", "le", "miantiao", "."], "Yesterday evening I went to a restaurant and ate noodles.")),
                        new("partner", null, new("b8-d1-t3", ["ni", "qu", "guo_exp", "zhongguo", "ma", "?"], "Have you ever been to China?")),
                        new("user", "Say you haven't been to China yet.", new("b8-d1-t4", ["wo", "meiyou", "qu", "guo_exp", "zhongguo", "."], "I haven't been to China.")),
                    ]),
                ]),
            new("b8-l3p", "b8", LessonKind.Practice, "Past & experiences drill",
                [],
                ["zuotian", "qunian", "yijing", "meiyou", "guo_exp", "zhongguo", "le", "qu", "chi", "he", "mai"],
                [
                    new("b8-l3p-s1", ["zuotian", "zaoshang", "wo", "he", "le", "yi", "bei", "kafei", "."], "Yesterday morning I drank a cup of coffee."),
                    new("b8-l3p-s2", ["wo", "yijing", "mai", "le", "nage", "lanse", "de", "."], "I already bought that blue one."),
                    new("b8-l3p-s3", ["ni", "he", "guo_exp", "zhongguo", "cha", "ma", "?"], "Have you ever drunk Chinese tea?"),
                    new("b8-l3p-s4", ["qunian", "wo", "meiyou", "qu", "zhongguo", "."], "Last year I didn't go to China."),
                ]),
            new("b8-l4", "b8", LessonKind.Review, "Your past & experiences!",
                [],
                ["zuotian", "qunian", "yijing", "meiyou", "guo_exp", "zhongguo", "le"],
                [
                    new("b8-l4-s1", ["wo", "yijing", "he", "le", "liang", "bei", "kafei", "."], "I already drank two cups of coffee."),
                    new("b8-l4-s2", ["zuotian", "wo", "mai", "le", "zhege", "xin", "de", "."], "Yesterday I bought this new one."),
                    new("b8-l4-s3", ["ni", "qu", "guo_exp", "{country}", "ma", "?"], "Have you ever been to {country}?"),
                    new("b8-l4-s4", ["wo", "de", "pengyou", "qunian", "qu", "le", "zhongguo", "."], "My friend went to China last year."),
                ],
                Dialogues:
                [
                    new("b8-d2", "Měi", "👩🏻", "Travel stories",
                    [
                        new("partner", null, new("b8-d2-t1", ["wo", "meiyou", "qu", "guo_exp", "{country}", ".", "ni", "chi", "guo_exp", "baozi", "ma", "?"], "I haven't been to {country}. Have you ever eaten steamed buns?")),
                        new("user", "Say you already ate steamed buns yesterday, awesome!", new("b8-d2-t2", ["zuotian", "wo", "yijing", "chi", "le", "baozi", ",", "tai", "hao", "le", "!"], "Yesterday I already ate steamed buns, awesome!")),
                        new("partner", null, new("b8-d2-t3", ["jintian", "ni", "he", "kafei", "le", "ma", "?"], "Did you drink coffee today?")),
                        new("user", "Say you already drank one cup of coffee.", new("b8-d2-t4", ["wo", "yijing", "he", "le", "yi", "bei", "kafei", "."], "I already drank one cup of coffee.")),
                    ]),
                ]),
        ]);

    public static readonly BlockDefinition Block9 = new(
        Id: "b9",
        Title: "Making plans & invitations",
        Emoji: "📅",
        Description: "Invite friends out, say what you'd like to do, and give reasons with yīnwèi ... suǒyǐ ...",
        Lessons:
        [
            new("b9-l1", "b9", LessonKind.Words, "Inviting & free time",
                ["xiang", "keyi", "yiqi", "he_with", "zhoumo", "youkong"],
                ["wo", "ni", "qu", "he", "kafei"],
                [
                    new("b9-l1-s1", ["zhoumo", "ni", "youkong", "ma", "?"], "Are you free this weekend?"),
                    new("b9-l1-s2", ["wo", "xiang", "he_with", "ni", "yiqi", "he", "kafei", "."], "I'd like to drink coffee with you."),
                ]),
            new("b9-l2", "b9", LessonKind.Words, "Because, so & sorry",
                ["yinwei", "suoyi", "duibuqi"],
                ["mang", "bu", "keyi", "qu"],
                [
                    new("b9-l2-s1", ["duibuqi", ",", "mingtian", "wo", "hen", "mang", "."], "Sorry, tomorrow I'm very busy."),
                    new("b9-l2-s2", ["yinwei", "wo", "hen", "lei", ",", "suoyi", "wo", "xiang", "qu", "jia", "."], "Because I'm very tired, so I'd like to go home."),
                ]),
            new("b9-l3", "b9", LessonKind.Phrases, "Making plans",
                [],
                ["xiang", "keyi", "yiqi", "zhoumo", "youkong", "yinwei", "suoyi", "duibuqi", "{hobby1}"],
                [
                    new("b9-l3-s1", ["mingtian", "wanshang", "ni", "youkong", "ma", "?"], "Are you free tomorrow evening?"),
                    new("b9-l3-s2", ["zhoumo", "wo", "xiang", "yiqi", "qu", "canting", "."], "On the weekend I'd like to go to a restaurant together."),
                    new("b9-l3-s3", ["duibuqi", ",", "yinwei", "wo", "tai", "mang", "le", ",", "suoyi", "bu", "keyi", "qu", "."], "Sorry, because I'm too busy, so I can't go."),
                    new("b9-l3-s4", ["zhoumo", "wo", "youkong", ",", "wo", "xiang", "{hobby1}", "."], "I'm free on the weekend, I'd like to do {hobby1}."),
                ],
                Dialogues:
                [
                    new("b9-d1", "Měi", "👩🏻", "Weekend coffee invite",
                    [
                        new("partner", null, new("b9-d1-t1", ["zhoumo", "ni", "youkong", "ma", "?"], "Are you free this weekend?")),
                        new("user", "Say you're free on the weekend and ask if you can drink coffee together.", new("b9-d1-t2", ["zhoumo", "wo", "youkong", ",", "keyi", "yiqi", "he", "kafei", "ma", "?"], "I'm free on the weekend, can we drink coffee together?")),
                        new("partner", null, new("b9-d1-t3", ["keyi", "!", "tai", "hao", "le", "!"], "Sure! Awesome!")),
                        new("user", "Ask what time tomorrow or say see you at 10 o'clock.", new("b9-d1-t4", ["tai", "hao", "le", ",", "shi10", "dian", "zaijian", "!"], "Awesome, see you at 10 o'clock!")),
                    ]),
                ]),
            new("b9-l3p", "b9", LessonKind.Practice, "Invitations & reasons",
                [],
                ["xiang", "keyi", "yiqi", "he_with", "zhoumo", "youkong", "yinwei", "suoyi", "duibuqi", "{hobby2}"],
                [
                    new("b9-l3p-s1", ["mingtian", "zhongwu", "keyi", "yiqi", "chi", "mifan", "ma", "?"], "Can we eat rice together tomorrow at noon?"),
                    new("b9-l3p-s2", ["wo", "xiang", "he_with", "pengyou", "yiqi", "qu", "canting", "."], "I'd like to go to a restaurant with friends."),
                    new("b9-l3p-s3", ["yinwei", "zhoumo", "wo", "youkong", ",", "suoyi", "wo", "xiang", "{hobby2}", "."], "Because I'm free on the weekend, so I'd like to do {hobby2}."),
                    new("b9-l3p-s4", ["duibuqi", ",", "jintian", "wanshang", "wo", "hen", "lei", "."], "Sorry, tonight I'm very tired."),
                ]),
            new("b9-l4", "b9", LessonKind.Review, "Plans & excuses!",
                [],
                ["xiang", "keyi", "yiqi", "zhoumo", "youkong", "yinwei", "suoyi", "duibuqi"],
                [
                    new("b9-l4-s1", ["yinwei", "jintian", "shi", "wo", "de", "shengri", ",", "suoyi", "wo", "hen", "kaixin", "!"], "Because today is my birthday, so I'm very happy!"),
                    new("b9-l4-s2", ["wo", "xiang", "mingtian", "zhongwu", "yiqi", "chi", "miantiao", "."], "I'd like to eat noodles together tomorrow at noon."),
                    new("b9-l4-s3", ["duibuqi", ",", "jintian", "wo", "meiyou", "youkong", "."], "Sorry, today I'm not free."),
                    new("b9-l4-s4", ["zhoumo", "keyi", "yiqi", "{hobby2}", "ma", "?"], "Can we do {hobby2} together on the weekend?"),
                ],
                Dialogues:
                [
                    new("b9-d2", "Měi", "👩🏻", "Rescheduling politely",
                    [
                        new("partner", null, new("b9-d2-t1", ["jintian", "wanshang", "keyi", "yiqi", "qu", "canting", "ma", "?"], "Can we go to a restaurant together tonight?")),
                        new("user", "Say sorry, because today you're too busy, so you can't go.", new("b9-d2-t2", ["duibuqi", ",", "yinwei", "jintian", "wo", "tai", "mang", "le", ",", "suoyi", "bu", "keyi", "qu", "."], "Sorry, because today I'm too busy, so I can't go.")),
                        new("partner", null, new("b9-d2-t3", ["zhoumo", "ne", "?"], "What about the weekend?")),
                        new("user", "Say you're free on the weekend and would like to go together!", new("b9-d2-t4", ["zhoumo", "wo", "youkong", ",", "wo", "xiang", "yiqi", "qu", "!"], "I'm free on the weekend, I'd like to go together!")),
                    ]),
                ]),
        ]);

    public static readonly BlockDefinition Block10 = new(
        Id: "b10",
        Title: "Weather, feelings & survival",
        Emoji: "🌦️",
        Description: "Talk about the weather and health, plus real-life lifesavers when talking with native speakers.",
        Lessons:
        [
            new("b10-l1", "b10", LessonKind.Words, "Weather",
                ["tianqi", "leng", "re", "xiayu"],
                ["jintian", "mingtian", "hen", "tai", "le"],
                [
                    new("b10-l1-s1", ["jintian", "tianqi", "hen", "leng", "."], "Today the weather is very cold."),
                    new("b10-l1-s2", ["jintian", "xiayu", "le", "."], "It rained / started raining today."),
                ]),
            new("b10-l2", "b10", LessonKind.Words, "Health & rest",
                ["shufu", "xiuxi", "bang"],
                ["bu", "xiang", "zai", "jia", "keyi"],
                [
                    new("b10-l2-s1", ["jintian", "wo", "bu", "shufu", "."], "Today I'm not feeling well."),
                    new("b10-l2-s2", ["wo", "xiang", "zai", "jia", "xiuxi", "."], "I'd like to rest at home."),
                ]),
            new("b10-l3", "b10", LessonKind.Words, "Survival Mandarin",
                ["ting", "dong", "shuo", "man", "zhongwen"],
                ["duibuqi", "bu", "keyi", "yidian"],
                [
                    new("b10-l3-s1", ["duibuqi", ",", "wo", "ting", "bu", "dong", "."], "Sorry, I don't understand.", "Sorry, I listen not understand."),
                    new("b10-l3-s2", ["ni", "keyi", "shuo", "man", "yidian", "ma", "?"], "Can you speak a bit slower?"),
                ]),
            new("b10-l4", "b10", LessonKind.Phrases, "Real-life lifesavers",
                [],
                ["tianqi", "leng", "re", "xiayu", "shufu", "xiuxi", "bang", "ting", "dong", "shuo", "man", "zhongwen"],
                [
                    new("b10-l4-s1", ["yinwei", "jintian", "xiayu", "le", ",", "suoyi", "wo", "zai", "jia", "xiuxi", "."], "Because it rained today, so I'm resting at home."),
                    new("b10-l4-s2", ["{home}", "de", "tianqi", "hen", "leng", "."], "The weather in {home} is very cold."),
                    new("b10-l4-s3", ["qingwen", ",", "ni", "keyi", "bang", "wo", "ma", "?"], "Excuse me, can you help me?"),
                    new("b10-l4-s4", ["duibuqi", ",", "wo", "ting", "bu", "dong", ",", "keyi", "shuo", "man", "yidian", "ma", "?"], "Sorry, I don't understand, can you speak a bit slower?"),
                ],
                Dialogues:
                [
                    new("b10-d1", "Local", "🌦️", "Asking someone to slow down",
                    [
                        new("partner", null, new("b10-d1-t1", ["jintian", "tianqi", "tai", "re", "le", ",", "ni", "yao", "he", "shenme", "?"], "Today's weather is too hot, what would you like to drink?")),
                        new("user", "Say sorry, you don't understand, and ask them to speak a bit slower.", new("b10-d1-t2", ["duibuqi", ",", "wo", "ting", "bu", "dong", ",", "keyi", "shuo", "man", "yidian", "ma", "?"], "Sorry, I don't understand, can you speak a bit slower?")),
                        new("partner", null, new("b10-d1-t3", ["hao", "!", "ni", "yao", "shui", "haishi", "cha", "?"], "OK! Do you want water or tea?")),
                        new("user", "Say now you understand! Order a glass of water, thanks.", new("b10-d1-t4", ["xianzai", "wo", "dong", "le", "!", "wo", "yao", "yi", "bei", "shui", ",", "xiexie", "."], "Now I understand! I want a glass of water, thanks.")),
                    ]),
                ]),
            new("b10-l4p", "b10", LessonKind.Practice, "Weather & survival drill",
                [],
                ["tianqi", "leng", "re", "xiayu", "shufu", "xiuxi", "bang", "ting", "dong", "shuo", "man", "zhongwen"],
                [
                    new("b10-l4p-s1", ["jintian", "tianqi", "tai", "leng", "le", ",", "wo", "xiang", "he", "cha", "."], "Today's weather is too cold, I'd like to drink tea."),
                    new("b10-l4p-s2", ["yinwei", "wo", "hen", "lei", ",", "suoyi", "wo", "xiang", "xiuxi", "."], "Because I'm very tired, so I'd like to rest."),
                    new("b10-l4p-s3", ["ni", "shuo", "de", "zhongwen", "hen", "hao", "!"], "The Chinese you speak is very good!"),
                    new("b10-l4p-s4", ["qingwen", ",", "ni", "keyi", "bang", "wo", "ma", "?", "xiexie", "!"], "Excuse me, can you help me? Thanks!"),
                ]),
            new("b10-l5", "b10", LessonKind.Review, "Weather & survival!",
                [],
                ["tianqi", "leng", "re", "xiayu", "shufu", "xiuxi", "bang", "ting", "dong", "shuo", "man", "zhongwen"],
                [
                    new("b10-l5-s1", ["yinwei", "wo", "bu", "shufu", ",", "suoyi", "jintian", "bu", "qu", "gongsi", "."], "Because I'm not feeling well, so today I'm not going to the office."),
                    new("b10-l5-s2", ["mingtian", "tianqi", "hen", "hao", ",", "bu", "leng", "ye", "bu", "re", "."], "Tomorrow's weather is very good, neither cold nor hot."),
                    new("b10-l5-s3", ["ni", "de", "zhongwen", "hen", "hao", "!"], "Your Chinese is very good!"),
                    new("b10-l5-s4", ["xiexie", "ni", "bang", "wo", "!"], "Thank you for helping me!", "Thank you (for) helping me!"),
                ],
                Tips:
                [
                    new(
                        "Using \"xièxie nǐ\" before an action",
                        "Standalone \"thank you\" is simply \"xièxie\", but when thanking someone for doing something specific, put \"nǐ\" right before the action.",
                        "xièxie nǐ bāng wǒ! = Thank you for helping me!"),
                ],
                Dialogues:
                [
                    new("b10-d2", "Měi", "👩🏻", "Rainy day check-in",
                    [
                        new("partner", null, new("b10-d2-t1", ["jintian", "xiayu", "le", ",", "ni", "shufu", "ma", "?"], "It's raining today, are you feeling well?")),
                        new("user", "Say you're a bit tired, so you want to rest at home.", new("b10-d2-t2", ["wo", "hen", "lei", ",", "suoyi", "wo", "xiang", "zai", "jia", "xiuxi", "."], "I'm very tired, so I'd like to rest at home.")),
                        new("partner", null, new("b10-d2-t3", ["hao", ",", "ni", "keyi", "he", "yi", "bei", "cha", "."], "OK, you can drink a cup of tea.")),
                        new("user", "Say thank you, see you on the weekend!", new("b10-d2-t4", ["xiexie", ",", "zhoumo", "zaijian", "!"], "Thank you, see you on the weekend!")),
                    ]),
                ]),
        ]);

    public static readonly BlockDefinition Block11 = new(
        Id: "b11",
        Title: "Expanding your vocabulary",
        Emoji: "🌱",
        Description: "Share opinions, talk about your learning journey, and put all 11 building blocks together!",
        Lessons:
        [
            new("b11-l1", "b11", LessonKind.Words, "Learning & opinions",
                ["xuexi", "nan", "jiandan", "juede"],
                ["zhongwen", "hen", "youqu", "bu"],
                [
                    new("b11-l1-s1", ["wo", "juede", "zhongwen", "hen", "youqu", "."], "I think Chinese is very interesting."),
                    new("b11-l1-s2", ["zhege", "hen", "jiandan", ",", "bu", "nan", "."], "This is very simple, not hard."),
                ]),
            new("b11-l2", "b11", LessonKind.Words, "Goals & persistence",
                ["danshi", "meitian", "xiwang", "geng"],
                ["xuexi", "zhongwen", "qu", "zhongguo", "hao"],
                [
                    new("b11-l2-s1", ["wo", "meitian", "xuexi", "zhongwen", "."], "I study Chinese every day."),
                    new("b11-l2-s2", ["wo", "xiwang", "qu", "zhongguo", "."], "I hope to go to China."),
                ]),
            new("b11-l3", "b11", LessonKind.Phrases, "Your Mandarin story",
                [],
                ["xuexi", "nan", "jiandan", "juede", "danshi", "meitian", "xiwang", "geng", "zhongwen", "{hobby1}"],
                [
                    new("b11-l3-s1", ["wo", "juede", "zhongwen", "you", "yidian", "nan", ",", "danshi", "hen", "youqu", "."], "I think Chinese is a bit hard, but very interesting."),
                    new("b11-l3-s2", ["wo", "meitian", "zaoshang", "xuexi", "zhongwen", "."], "Every morning I study Chinese."),
                    new("b11-l3-s3", ["wo", "xiwang", "wo", "de", "zhongwen", "geng", "hao", "."], "I hope my Chinese gets even better."),
                    new("b11-l3-s4", ["wo", "hen", "mang", ",", "danshi", "wo", "meitian", "xuexi", "."], "I'm very busy, but I study every day."),
                ]),
            new("b11-l3p", "b11", LessonKind.Practice, "Opinions & goals drill",
                [],
                ["xuexi", "nan", "jiandan", "juede", "danshi", "meitian", "xiwang", "geng", "zhongwen", "zhongguo"],
                [
                    new("b11-l3p-s1", ["wo", "juede", "xuexi", "zhongwen", "hen", "youqu", "."], "I think learning Chinese is very interesting."),
                    new("b11-l3p-s2", ["zhege", "bu", "jiandan", ",", "danshi", "wo", "hen", "xihuan", "."], "This isn't simple, but I really like it."),
                    new("b11-l3p-s3", ["meitian", "wanshang", "wo", "xuexi", "zhongwen", "."], "Every evening I study Chinese."),
                    new("b11-l3p-s4", ["wo", "xiwang", "mingtian", "tianqi", "geng", "hao", "."], "I hope tomorrow's weather is even better."),
                ]),
            new("b11-l4", "b11", LessonKind.Review, "Graduation conversation!",
                [],
                ["xuexi", "nan", "jiandan", "juede", "danshi", "meitian", "xiwang", "geng", "zhongwen", "zhongguo"],
                [
                    new("b11-l4-s1", ["ni", "hao", "!", "wo", "jiao", "{name}", ",", "wo", "shi", "{nationality}", ",", "jinnian", "{age}", "sui", "."], "Hi! I'm {name}, I'm {nationality}, and I'm {age} years old this year."),
                    new("b11-l4-s2", ["wo", "zhu", "zai", "{home}", ",", "wo", "shi", "{occupation}", "."], "I live in {home}, and I'm {occupation}."),
                    new("b11-l4-s3", ["wo", "xihuan", "{hobby1}", ",", "ye", "meitian", "xuexi", "zhongwen", "."], "I like {hobby1}, and I also study Chinese every day."),
                    new("b11-l4-s4", ["wo", "juede", "zhongwen", "bu", "jiandan", ",", "danshi", "hen", "youqu", ",", "wo", "xiwang", "qu", "zhongguo", "!"], "I think Chinese isn't simple, but it's very interesting, and I hope to go to China!"),
                ],
                Dialogues:
                [
                    new("b11-d1", "Měi", "🎓", "Full conversation with Měi",
                    [
                        new("partner", null, new("b11-d1-t1", ["ni", "hao", ",", "{name}", "!", "ni", "meitian", "xuexi", "zhongwen", "ma", "?"], "Hi, {name}! Do you study Chinese every day?")),
                        new("user", "Say you study Chinese every day; you think it's a bit hard, but very interesting.", new("b11-d1-t2", ["wo", "meitian", "xuexi", "zhongwen", ".", "wo", "juede", "nan", ",", "danshi", "hen", "youqu", "."], "I study Chinese every day. I think it's hard, but very interesting.")),
                        new("partner", null, new("b11-d1-t3", ["ni", "de", "zhongwen", "yijing", "hen", "hao", "le", "!", "ni", "xiwang", "qu", "zhongguo", "ma", "?"], "Your Chinese is already really good! Do you hope to go to China?")),
                        new("user", "Say yes, you hope to go to China and eat noodles with friends!", new("b11-d1-t4", ["wo", "xiwang", "qu", "zhongguo", ",", "he_with", "pengyou", "yiqi", "chi", "miantiao", "!"], "I hope to go to China and eat noodles with friends!")),
                    ]),
                ]),
        ]);
}
