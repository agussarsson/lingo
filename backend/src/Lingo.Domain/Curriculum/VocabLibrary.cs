namespace Lingo.Domain.Curriculum;

public sealed record VocabEntry(string Pinyin, string Hanzi, string English, string? Note = null);
public sealed record CountryEntry(string Pinyin, string Hanzi, string English, string Demonym);
public sealed record HobbyEntry(string Pinyin, string Hanzi, string English, string Emoji);

public static class VocabLibrary
{
    public static readonly IReadOnlyDictionary<string, VocabEntry> Core = new Dictionary<string, VocabEntry>
    {
        ["ni"] = new("nǐ", "你", "you", "Two 3rd tones in a row: the first one sounds like a 2nd tone. \"nǐ hǎo\" sounds like \"ní hǎo\" but is still written nǐ hǎo."),
        ["wo"] = new("wǒ", "我", "I / me"),
        ["hao"] = new("hǎo", "好", "good / OK"),
        ["hen"] = new("hěn", "很", "very", "Usually placed before adjectives just to link them: \"wǒ hěn hǎo\" = I am good."),
        ["xiexie"] = new("xièxie", "谢谢", "thank you", "The second \"xie\" is toneless (neutral tone)."),
        ["zaijian"] = new("zàijiàn", "再见", "goodbye", "Literally \"again see\"."),
        ["ma"] = new("ma", "吗", "(yes/no question word)", "Put ma at the end of a statement to turn it into a yes/no question. Neutral tone, so no tone mark."),
        ["jiao"] = new("jiào", "叫", "to be called"),
        ["shenme"] = new("shénme", "什么", "what"),
        ["mingzi"] = new("míngzi", "名字", "name"),
        ["shi"] = new("shì", "是", "to be (am / is / are)"),
        ["de"] = new("de", "的", "(possessive) 's / my / your", "wǒ de = my, nǐ de = your. Neutral tone."),
        ["ne"] = new("ne", "呢", "and ...? / what about ...?", "Bounce a question back: \"nǐ ne?\" = and you?"),
        ["renshi"] = new("rènshi", "认识", "to get to know (someone)"),
        ["gaoxing"] = new("gāoxìng", "高兴", "glad / happy"),
        ["ye"] = new("yě", "也", "also / too", "Goes before the verb: \"wǒ yě shì ...\" = I am also ..."),
        ["na"] = new("nǎ", "哪", "which"),
        ["guo"] = new("guó", "国", "country"),
        ["ren"] = new("rén", "人", "person"),
        ["bu"] = new("bù", "不", "not", "bù becomes bú before a 4th-tone syllable: \"bú shì\" (am not)."),
        ["zhu"] = new("zhù", "住", "to live (somewhere)"),
        ["zai"] = new("zài", "在", "in / at"),
        ["nar"] = new("nǎr", "哪儿", "where"),
        ["zuo"] = new("zuò", "做", "to do / to make"),
        ["gongzuo"] = new("gōngzuò", "工作", "work / job"),
        ["xihuan"] = new("xǐhuan", "喜欢", "to like"),
        // Block 2 — Numbers, age & birthday
        ["yi"] = new("yī", "一", "one (1)"),
        ["er"] = new("èr", "二", "two (2)"),
        ["san"] = new("sān", "三", "three (3)"),
        ["si"] = new("sì", "四", "four (4)"),
        ["wu"] = new("wǔ", "五", "five (5)"),
        ["liu"] = new("liù", "六", "six (6)"),
        ["qi"] = new("qī", "七", "seven (7)"),
        ["ba"] = new("bā", "八", "eight (8)"),
        ["jiu"] = new("jiǔ", "九", "nine (9)"),
        ["shi10"] = new("shí", "十", "ten (10)", "2nd tone (rising) — different from shì (4th tone, to be)."),
        ["shiyi"] = new("shíyī", "十一", "eleven (11)", "Literally 10 + 1. Numbers 11–19 all follow shí + digit."),
        ["ershi"] = new("èrshí", "二十", "twenty (20)", "Literally 2 × 10. Tens all follow digit + shí."),
        ["duo"] = new("duō", "多", "how / many", "Combined with dà (big): duō dà = how old?"),
        ["da"] = new("dà", "大", "big / old"),
        ["sui"] = new("suì", "岁", "years old", "No need for shì (to be): just say \"wǒ 31 suì\"!"),
        ["jinnian"] = new("jīnnián", "今年", "this year"),
        ["yue"] = new("yuè", "月", "month", "Months are simply number + yuè: yī yuè = January, sì yuè = April."),
        ["hao_day"] = new("hào", "号", "day (of month)", "4th tone — different from hǎo (3rd tone, good)."),
        ["shengri"] = new("shēngrì", "生日", "birthday", "Literally \"birth day\"."),
        ["jintian"] = new("jīntiān", "今天", "today"),
        ["ji"] = new("jǐ", "几", "which / how many (small number)", "Used for dates: \"jǐ yuè jǐ hào?\" = what month and day?"),
        // Block 3 — Ordering food & drinks
        ["yao"] = new("yào", "要", "to want / to order", "The go-to verb when ordering: \"wǒ yào ...\" = I'd like ..."),
        ["he"] = new("hē", "喝", "to drink"),
        ["bei"] = new("bēi", "杯", "cup / glass (measure word)", "Put between a number and a drink: \"yī bēi kāfēi\" = one cup of coffee."),
        ["shui"] = new("shuǐ", "水", "water"),
        ["cha"] = new("chá", "茶", "tea"),
        ["kafei"] = new("kāfēi", "咖啡", "coffee"),
        ["haishi"] = new("háishi", "还是", "or (in questions)", "Used when offering a choice in a question: \"chá háishi kāfēi?\" = tea or coffee?"),
        ["chi"] = new("chī", "吃", "to eat"),
        ["mifan"] = new("mǐfàn", "米饭", "rice"),
        ["miantiao"] = new("miàntiáo", "面条", "noodles"),
        ["baozi"] = new("bāozi", "包子", "steamed bun(s)"),
        ["ge"] = new("gè", "个", "(general measure word)", "The most common measure word in Mandarin: \"yī gè bāozi\" = one steamed bun."),
        ["liang"] = new("liǎng", "两", "two (before a measure word)", "Use liǎng instead of èr when counting things: \"liǎng bēi chá\" = two cups of tea."),
        ["duoshao"] = new("duōshao", "多少", "how much / how many"),
        ["qian"] = new("qián", "钱", "money"),
        ["kuai"] = new("kuài", "块", "yuan / bucks (currency)", "Everyday spoken word for Chinese currency: \"shí kuài\" = 10 yuan."),
        ["maidan"] = new("mǎidān", "买单", "check / bill (at a restaurant)", "Literally \"buy the bill\" — say this when you're ready to pay."),
        ["qingwen"] = new("qǐngwèn", "请问", "excuse me / may I ask"),
    };

    public static readonly IReadOnlyDictionary<string, CountryEntry> Countries = new Dictionary<string, CountryEntry>
    {
        ["australia"] = new("Àodàlìyà", "澳大利亚", "Australia", "Australian"),
        ["brazil"] = new("Bāxī", "巴西", "Brazil", "Brazilian"),
        ["canada"] = new("Jiānádà", "加拿大", "Canada", "Canadian"),
        ["china"] = new("Zhōngguó", "中国", "China", "Chinese"),
        ["denmark"] = new("Dānmài", "丹麦", "Denmark", "Danish"),
        ["finland"] = new("Fēnlán", "芬兰", "Finland", "Finnish"),
        ["france"] = new("Fǎguó", "法国", "France", "French"),
        ["germany"] = new("Déguó", "德国", "Germany", "German"),
        ["india"] = new("Yìndù", "印度", "India", "Indian"),
        ["italy"] = new("Yìdàlì", "意大利", "Italy", "Italian"),
        ["japan"] = new("Rìběn", "日本", "Japan", "Japanese"),
        ["mexico"] = new("Mòxīgē", "墨西哥", "Mexico", "Mexican"),
        ["netherlands"] = new("Hélán", "荷兰", "the Netherlands", "Dutch"),
        ["norway"] = new("Nuówēi", "挪威", "Norway", "Norwegian"),
        ["poland"] = new("Bōlán", "波兰", "Poland", "Polish"),
        ["korea"] = new("Hánguó", "韩国", "South Korea", "Korean"),
        ["spain"] = new("Xībānyá", "西班牙", "Spain", "Spanish"),
        ["sweden"] = new("Ruìdiǎn", "瑞典", "Sweden", "Swedish"),
        ["uk"] = new("Yīngguó", "英国", "the UK", "British"),
        ["usa"] = new("Měiguó", "美国", "the USA", "American"),
    };

    public static readonly IReadOnlyDictionary<string, VocabEntry> Occupations = new Dictionary<string, VocabEntry>
    {
        ["student"] = new("xuésheng", "学生", "student"),
        ["teacher"] = new("lǎoshī", "老师", "teacher"),
        ["doctor"] = new("yīshēng", "医生", "doctor"),
        ["nurse"] = new("hùshi", "护士", "nurse"),
        ["engineer"] = new("gōngchéngshī", "工程师", "engineer"),
        ["programmer"] = new("chéngxùyuán", "程序员", "programmer"),
        ["designer"] = new("shèjìshī", "设计师", "designer"),
        ["lawyer"] = new("lǜshī", "律师", "lawyer"),
        ["chef"] = new("chúshī", "厨师", "chef"),
        ["accountant"] = new("kuàijì", "会计", "accountant"),
        ["manager"] = new("jīnglǐ", "经理", "manager"),
        ["salesperson"] = new("xiāoshòuyuán", "销售员", "salesperson"),
        ["artist"] = new("yìshùjiā", "艺术家", "artist"),
        ["musician"] = new("yīnyuèjiā", "音乐家", "musician"),
        ["officeworker"] = new("zhíyuán", "职员", "office worker"),
        ["owner"] = new("lǎobǎn", "老板", "business owner"),
    };

    public static readonly IReadOnlyDictionary<string, HobbyEntry> Hobbies = new Dictionary<string, HobbyEntry>
    {
        ["reading"] = new("kàn shū", "看书", "reading", "📚"),
        ["music"] = new("tīng yīnyuè", "听音乐", "listening to music", "🎧"),
        ["movies"] = new("kàn diànyǐng", "看电影", "watching movies", "🎬"),
        ["sports"] = new("yùndòng", "运动", "doing sports", "🏋️"),
        ["running"] = new("pǎobù", "跑步", "running", "🏃"),
        ["swimming"] = new("yóuyǒng", "游泳", "swimming", "🏊"),
        ["cooking"] = new("zuò fàn", "做饭", "cooking", "🍳"),
        ["travel"] = new("lǚyóu", "旅游", "traveling", "✈️"),
        ["drawing"] = new("huà huà", "画画", "drawing", "🎨"),
        ["singing"] = new("chàng gē", "唱歌", "singing", "🎤"),
        ["dancing"] = new("tiào wǔ", "跳舞", "dancing", "💃"),
        ["gaming"] = new("wán yóuxì", "玩游戏", "playing games", "🎮"),
        ["football"] = new("tī zúqiú", "踢足球", "playing football", "⚽"),
        ["basketball"] = new("dǎ lánqiú", "打篮球", "playing basketball", "🏀"),
        ["hiking"] = new("pá shān", "爬山", "hiking", "🥾"),
        ["photography"] = new("pāi zhào", "拍照", "taking photos", "📷"),
        ["shopping"] = new("guàngjiē", "逛街", "shopping", "🛍️"),
        ["coffee"] = new("hē kāfēi", "喝咖啡", "drinking coffee", "☕"),
    };

    public static readonly IReadOnlyList<string> DislikeOrder =
        ["shopping", "running", "dancing", "singing", "cooking", "hiking", "gaming", "swimming"];
}
