namespace Lingo.Domain.Curriculum;

public static class FrenchBlocks1To4
{
    public static readonly BlockDefinition Block1 = new(
        Id: "fr-b1",
        Title: "Spoken glue & core verbs",
        Emoji: "🗣️",
        Description: "Sound natural right away with everyday French connectors and the high-frequency verbs that drive spoken conversation.",
        Lessons:
        [
            new("fr-b1-l1", "fr-b1", LessonKind.Words, "Spoken connectors",
                ["fr:en_fait", "fr:du_coup", "fr:par_contre", "fr:quand_meme", "fr:dailleurs", "fr:bref", "fr:franchement", "fr:plutot"],
                [],
                [
                    new("fr-b1-l1-s1", ["fr:franchement", ",", "fr:plutot", "fr:quand_meme", "."], "Honestly, rather still.", "Short connector combo."),
                    new("fr-b1-l1-s2", ["fr:en_fait", ",", "fr:par_contre", ",", "fr:du_coup", "."], "Actually, on the other hand, so."),
                ],
                Tips:
                [
                    new(
                        "Why connectors unlock spoken French",
                        "Natives rely on tiny filler bridges like 'en fait', 'du coup', and 'quand même' to buy thinking time and connect thoughts smoothly. Dropping them into your speech immediately makes you sound much more fluent.",
                        "En fait, c'est plutôt bien quand même ! (Actually, it's pretty good anyway!)"),
                ]),

            new("fr-b1-l2", "fr-b1", LessonKind.Phrases, "Core verbs in real speech",
                ["fr:cest", "fr:on", "fr:je_suis", "fr:jai", "fr:je_fais", "fr:je_vais", "fr:je_peux", "fr:je_veux", "fr:je_dois", "fr:je_sais", "fr:mais", "fr:vraiment", "fr:aussi", "fr:bien", "fr:temps", "fr:de_temps", "fr:parler", "fr:francais", "fr:un_peu", "fr:aujourdhui", "fr:on_peut", "fr:je_nai_pas", "fr:je_ne_sais_pas", "fr:ce_nest_pas"],
                ["fr:en_fait", "fr:du_coup", "fr:par_contre", "fr:quand_meme", "fr:franchement", "fr:plutot"],
                [
                    new("fr-b1-l2-s1", ["fr:en_fait", ",", "fr:je_peux", "fr:parler", "fr:francais", "fr:un_peu", "."], "Actually, I can speak French a little."),
                    new("fr-b1-l2-s2", ["fr:franchement", ",", "fr:cest", "fr:plutot", "fr:bien", "fr:quand_meme", "."], "Honestly, it's pretty good anyway."),
                    new("fr-b1-l2-s3", ["fr:je_nai_pas", "fr:de_temps", "fr:aujourdhui", ",", "fr:du_coup", "fr:je_dois", "fr:parler", "fr:un_peu", "."], "I don't have time today, so I have to talk briefly."),
                    new("fr-b1-l2-s4", ["fr:je_ne_sais_pas", ",", "fr:mais", "fr:on_peut", "fr:parler", "fr:francais", "."], "I don't know, but we can speak French."),
                    new("fr-b1-l2-s5", ["fr:par_contre", ",", "fr:ce_nest_pas", "fr:vraiment", "fr:bien", "."], "On the other hand, it isn't really good."),
                ],
                Tips:
                [
                    new(
                        "Use \"on\" instead of \"nous\" when speaking",
                        "In everyday spoken French, 'on' almost always replaces 'nous' for 'we' — and it takes the easier 3rd-person singular verb form!",
                        "On peut parler français. (We can speak French.)"),
                    new(
                        "Negation turns \"du / le\" into \"de\"",
                        "After 'ne ... pas', quantities and partitives simplify to 'de': 'J'ai le temps' → 'Je n'ai pas de temps'.",
                        "Je n'ai pas de temps aujourd'hui."),
                ],
                FillBlanks:
                [
                    new("fr-b1-fb1", "Aujourd'hui, je ", " parler français.", "veux", "vouloir · présent", "Today, I want to speak French.", ["veut", "voulais", "voudra"], "Je/tu take -x with vouloir & pouvoir: je veux, je peux."),
                    new("fr-b1-fb2", "En fait, je ", " finir maintenant.", "dois", "devoir · présent", "Actually, I have to finish now.", ["doit", "devoir", "du"], "Devoir: je dois, tu dois, il/on doit."),
                    new("fr-b1-fb3", "Franchement, je ne ", " pas.", "sais", "savoir · présent", "Honestly, I don't know.", ["sait", "savoir", "connais"], "Savoir (facts): je sais, tu sais, il/on sait."),
                    new("fr-b1-fb4", "Du coup, on ", " essayer !", "peut", "pouvoir · avec 'on'", "So we can try!", ["peux", "pouvons", "pouvez"], "'On' always takes the il/elle verb ending: on peut, on fait, on va."),
                ]),

            new("fr-b1-l3", "fr-b1", LessonKind.Practice, "Connecting ideas naturally",
                ["fr:essayer", "fr:comprendre", "fr:souvent", "fr:maintenant", "fr:ici", "fr:tres", "fr:trop", "fr:salut", "fr:ca_va", "fr:merci", "fr:et_toi", "fr:on_va", "fr:tu_peux"],
                ["fr:en_fait", "fr:du_coup", "fr:par_contre", "fr:quand_meme", "fr:dailleurs", "fr:bref", "fr:franchement", "fr:plutot", "fr:je_peux", "fr:je_veux", "fr:je_dois", "fr:je_sais", "fr:cest", "fr:mais", "fr:parler", "fr:francais"],
                [
                    new("fr-b1-l3-s1", ["fr:dailleurs", ",", "fr:je_veux", "fr:essayer", "fr:ici", "."], "By the way, I want to try here."),
                    new("fr-b1-l3-s2", ["fr:je_peux", "fr:comprendre", "fr:souvent", ",", "fr:par_contre", "fr:je_dois", "fr:parler", "fr:souvent", "."], "I can understand often, on the other hand I have to speak often."),
                    new("fr-b1-l3-s3", ["fr:bref", ",", "fr:on_va", "fr:essayer", "fr:maintenant", "!"], "Anyway, we're going to try now!"),
                    new("fr-b1-l3-s4", ["fr:franchement", ",", "fr:cest", "fr:tres", "fr:bien", "fr:ici", "."], "Honestly, it's very good here."),
                ],
                FillBlanks:
                [
                    new("fr-b1-fb5", "En fait, on ", " essayer maintenant.", "va", "aller · avec 'on'", "Actually, we're going to try now.", ["vais", "allons", "allez"], "'On' uses the 3rd-person singular: on va."),
                    new("fr-b1-fb6", "Je ", " très bien ce que tu dis.", "comprends", "comprendre · présent", "I understand very well what you're saying.", ["comprend", "comprendre", "compris"], "Comprendre follows prendre: je comprends, tu comprends, il comprend."),
                ],
                Dialogues:
                [
                    new("fr-b1-d1", "Camille", "👩🏼", "Warming up your French",
                    [
                        new("partner", null, new("fr-b1-d1-t1", ["fr:salut", "!", "fr:ca_va", "fr:aujourdhui", "?"], "Hi! How's it going today?")),
                        new("user", "Say you're doing very well, thanks, and ask how she is.", new("fr-b1-d1-t2", ["fr:ca_va", "fr:tres", "fr:bien", ",", "fr:merci", ",", "fr:et_toi", "?"], "It's going very well, thanks, and you?")),
                        new("partner", null, new("fr-b1-d1-t3", ["fr:tres", "fr:bien", "!", "fr:tu_peux", "fr:parler", "fr:francais", "fr:maintenant", "?"], "Very well! Can you speak French now?")),
                        new("user", "Say actually you want to try often!", new("fr-b1-d1-t4", ["fr:en_fait", ",", "fr:je_veux", "fr:essayer", "fr:souvent", "!"], "Actually, I want to try often!")),
                    ]),
                ]),

            new("fr-b1-l4", "fr-b1", LessonKind.Review, "Spoken glue review",
                ["fr:tout", "fr:rien", "fr:ca", "fr:venir"],
                ["fr:en_fait", "fr:du_coup", "fr:par_contre", "fr:quand_meme", "fr:dailleurs", "fr:bref", "fr:franchement", "fr:plutot", "fr:cest", "fr:on_peut", "fr:je_dois", "fr:je_veux", "fr:je_sais", "fr:parler", "fr:francais", "fr:comprendre", "fr:essayer", "fr:aujourdhui", "fr:ici"],
                [
                    new("fr-b1-l4-s1", ["fr:franchement", ",", "fr:cest", "fr:plutot", "fr:bien", "fr:aujourdhui", "."], "Honestly, it's rather good today."),
                    new("fr-b1-l4-s2", ["fr:je_dois", "fr:venir", "fr:ici", ",", "fr:du_coup", "fr:on_peut", "fr:parler", "fr:francais", "."], "I have to come here, so we can speak French."),
                    new("fr-b1-l4-s3", ["fr:dailleurs", ",", "fr:je_sais", "fr:comprendre", "fr:tout", "fr:quand_meme", "."], "By the way, I know how to understand everything anyway."),
                    new("fr-b1-l4-s4", ["fr:bref", ",", "fr:je_veux", "fr:essayer", "fr:ca", "!"], "Anyway, I want to try that!"),
                ],
                FillBlanks:
                [
                    new("fr-b1-fb7", "D'ailleurs, je ", " du sport souvent.", "fais", "faire · présent", "By the way, I work out often.", ["fait", "faire", "font"], "Faire: je fais, tu fais, il/on fait."),
                    new("fr-b1-fb8", "Bref, je ", " vraiment content.", "suis", "être · présent", "Anyway, I am really happy.", ["es", "est", "ai"], "Être: je suis, tu es, il/on est."),
                ]),
        ]);

    public static readonly BlockDefinition Block2 = new(
        Id: "fr-b2",
        Title: "Telling stories in the past",
        Emoji: "📖",
        Description: "Master Passé Composé vs. Imparfait so you can recount your weekend, trips, and anecdotes effortlessly.",
        Lessons:
        [
            new("fr-b2-l1", "fr-b2", LessonKind.Words, "Past time & story markers",
                ["fr:hier", "fr:semaine_derniere", "fr:tout_a_coup", "fr:finalement", "fr:pendant_que", "fr:avant", "fr:apres", "fr:deja", "fr:encore"],
                ["fr:du_coup", "fr:quand_meme"],
                [
                    new("fr-b2-l1-s1", ["fr:hier", ",", "fr:finalement", ",", "fr:du_coup", "."], "Yesterday, in the end, so."),
                    new("fr-b2-l1-s2", ["fr:semaine_derniere", ",", "fr:tout_a_coup", "."], "Last week, suddenly."),
                ],
                Tips:
                [
                    new(
                        "Watch out for \"finalement\"!",
                        "In French, 'finalement' usually means 'in the end / after all' (a change of plan or conclusion), not impatient 'finally!' (which is 'enfin !').",
                        "Finalement, je suis resté chez moi. (In the end, I stayed home.)"),
                ]),

            new("fr-b2-l2", "fr-b2", LessonKind.Phrases, "Passé composé vs. Imparfait",
                ["fr:jai_fait", "fr:jai_vu", "fr:jai_pris", "fr:je_suis_alle", "fr:je_suis_rentre", "fr:cetait", "fr:il_faisait", "fr:jetais", "fr:javais", "fr:on_parlait", "fr:le_film", "fr:le_train", "fr:beau", "fr:tard", "fr:chez_moi", "fr:au_cinema", "fr:fatigues", "fr:super"],
                ["fr:hier", "fr:semaine_derniere", "fr:tout_a_coup", "fr:finalement", "fr:pendant_que", "fr:du_coup", "fr:mais", "fr:tres"],
                [
                    new("fr-b2-l2-s1", ["fr:hier", ",", "fr:je_suis_alle", "fr:au_cinema", ",", "fr:cetait", "fr:super", "!"], "Yesterday, I went to the cinema, it was great!"),
                    new("fr-b2-l2-s2", ["fr:il_faisait", "fr:beau", ",", "fr:du_coup", "fr:jai_pris", "fr:le_train", "."], "The weather was nice, so I took the train."),
                    new("fr-b2-l2-s3", ["fr:jetais", "fr:tres", "fr:fatigues", ",", "fr:finalement", "fr:je_suis_rentre", "fr:chez_moi", "."], "I was very tired, so in the end I went home."),
                    new("fr-b2-l2-s4", ["fr:semaine_derniere", ",", "fr:jai_vu", "fr:le_film", ",", "fr:cetait", "fr:super", "."], "Last week, I saw the movie, it was great."),
                    new("fr-b2-l2-s5", ["fr:je_suis_rentre", "fr:tard", "fr:hier", "."], "I came home late yesterday."),
                ],
                Tips:
                [
                    new(
                        "The cinema rule: Imparfait = scenery, Passé composé = action",
                        "Use Imparfait (c'était, il faisait, j'étais, on parlait) to paint the background or state of mind. Use Passé composé (je suis allé, j'ai vu, j'ai pris) for specific events that moved the story forward.",
                        "Il faisait beau (scenery), du coup je suis allé au cinéma (action)."),
                    new(
                        "Movement verbs take \"être\" in the past",
                        "Aller, venir, rentrer, partir, arriver, rester use être instead of avoir: 'je suis allé' (NEVER 'j'ai allé'!).",
                        "Je suis allé · Je suis rentré · Je suis venu"),
                ],
                FillBlanks:
                [
                    new("fr-b2-fb1", "Hier, je ", " au cinéma.", "suis allé", "aller · passé composé", "Yesterday, I went to the cinema.", ["ai allé", "allais", "vais"], "Aller always takes 'être' in passé composé: je suis allé(e)."),
                    new("fr-b2-fb2", "Le film ", " vraiment super !", "était", "être · imparfait (description)", "The movie was really great!", ["a été", "est", "sera"], "Descriptions and impressions in the past use imparfait: c'était / il était."),
                    new("fr-b2-fb3", "Pendant qu'on ", ", il a commencé à pleuvoir.", "parlait", "parler · imparfait (ongoing)", "While we were talking, it started to rain.", ["a parlé", "parle", "parlera"], "'Pendant que' introduces an ongoing background action → imparfait."),
                    new("fr-b2-fb4", "Hier soir, j'", " le dernier train.", "ai pris", "prendre · passé composé", "Last night, I took the last train.", ["suis pris", "prenais", "prends"], "Prendre takes avoir + irregular past participle 'pris'."),
                ]),

            new("fr-b2-l3", "fr-b2", LessonKind.Practice, "Setting the scene & plot twists",
                ["fr:il_a_commence", "fr:a_pleuvoir", "fr:en_ville", "fr:on_a_vu", "fr:on_est_alle", "fr:quand", "fr:tu_as_fait", "fr:quoi", "fr:ce_weekend"],
                ["fr:hier", "fr:tout_a_coup", "fr:finalement", "fr:pendant_que", "fr:je_suis_alle", "fr:je_suis_rentre", "fr:cetait", "fr:il_faisait", "fr:on_parlait", "fr:le_film", "fr:beau", "fr:tard", "fr:chez_moi", "fr:super", "fr:du_coup"],
                [
                    new("fr-b2-l3-s1", ["fr:pendant_que", "fr:on_parlait", ",", "fr:tout_a_coup", "fr:il_a_commence", "fr:a_pleuvoir", "."], "While we were talking, suddenly it started to rain."),
                    new("fr-b2-l3-s2", ["fr:ce_weekend", ",", "fr:on_est_alle", "fr:en_ville", "."], "This weekend, we went downtown."),
                    new("fr-b2-l3-s3", ["fr:on_a_vu", "fr:le_film", ",", "fr:cetait", "fr:super", "!"], "We saw the movie, it was great!"),
                    new("fr-b2-l3-s4", ["fr:il_faisait", "fr:beau", ",", "fr:du_coup", "fr:je_suis_rentre", "fr:tard", "."], "The weather was nice, so I came home late."),
                ],
                FillBlanks:
                [
                    new("fr-b2-fb5", "Il ", " super beau hier matin.", "faisait", "faire · imparfait (weather)", "The weather was super nice yesterday morning.", ["a fait", "fait", "fera"], "Past weather background almost always takes imparfait: il faisait beau/froid."),
                    new("fr-b2-fb6", "Finalement, je ", " chez moi très tard.", "suis rentré", "rentrer · passé composé", "In the end, I got home very late.", ["ai rentré", "rentrais", "rentre"], "Rentrer (to return home) takes être: je suis rentré(e)."),
                ],
                Dialogues:
                [
                    new("fr-b2-d1", "Lucas", "👨🏻", "Catching up on the weekend",
                    [
                        new("partner", null, new("fr-b2-d1-t1", ["fr:salut", "!", "fr:tu_as_fait", "fr:quoi", "fr:ce_weekend", "?"], "Hey! What did you do this weekend?")),
                        new("user", "Say you went downtown and saw the movie, and it was great.", new("fr-b2-d1-t2", ["fr:je_suis_alle", "fr:en_ville", "fr:et_toi", "?"], "I went downtown, and you?")),
                        new("partner", null, new("fr-b2-d1-t3", ["fr:on_a_vu", "fr:le_film", ",", "fr:cetait", "fr:super", "!"], "We saw the movie, it was great!")),
                        new("user", "Say suddenly it started to rain, so you went home.", new("fr-b2-d1-t4", ["fr:tout_a_coup", "fr:il_a_commence", "fr:a_pleuvoir", ",", "fr:du_coup", "fr:je_suis_rentre", "fr:chez_moi", "."], "Suddenly it started to rain, so I went home.")),
                    ]),
                ]),

            new("fr-b2-l4", "fr-b2", LessonKind.Review, "Past stories review",
                [],
                ["fr:hier", "fr:semaine_derniere", "fr:tout_a_coup", "fr:finalement", "fr:pendant_que", "fr:deja", "fr:jai_fait", "fr:jai_vu", "fr:jai_pris", "fr:je_suis_alle", "fr:je_suis_rentre", "fr:cetait", "fr:il_faisait", "fr:jetais", "fr:on_parlait", "fr:le_film", "fr:le_train", "fr:beau", "fr:tard", "fr:chez_moi", "fr:au_cinema", "fr:fatigues"],
                [
                    new("fr-b2-l4-s1", ["fr:semaine_derniere", ",", "fr:jai_pris", "fr:le_train", "fr:tard", "."], "Last week, I took the train late."),
                    new("fr-b2-l4-s2", ["fr:jetais", "fr:fatigues", ",", "fr:mais", "fr:je_suis_alle", "fr:au_cinema", "fr:quand_meme", "."], "I was tired, but I went to the cinema anyway."),
                    new("fr-b2-l4-s3", ["fr:jai_vu", "fr:le_film", "fr:hier", "."], "I saw the movie yesterday."),
                    new("fr-b2-l4-s4", ["fr:il_faisait", "fr:beau", ",", "fr:finalement", "fr:cetait", "fr:super", "!"], "The weather was nice, in the end it was awesome!"),
                ],
                FillBlanks:
                [
                    new("fr-b2-fb7", "Quand j'étais jeune, j'", " beaucoup de temps.", "avais", "avoir · imparfait", "When I was young, I had a lot of time.", ["ai eu", "ai", "aurai"], "Past habits and long states use imparfait: j'avais."),
                    new("fr-b2-fb8", "Hier, nous avons mangé puis j'", " un film.", "ai vu", "voir · passé composé", "Yesterday, we ate and then I saw a movie.", ["suis vu", "voyais", "vois"], "Voir takes avoir + irregular past participle 'vu'."),
                ]),
        ]);

    public static readonly BlockDefinition Block3 = new(
        Id: "fr-b3",
        Title: "Plans, politeness & hypotheses",
        Emoji: "🗺️",
        Description: "Talk about future plans, soften requests with the conditionnel, and express 'what if' scenarios cleanly.",
        Lessons:
        [
            new("fr-b3-l1", "fr-b3", LessonKind.Words, "Future & polite builders",
                ["fr:demain", "fr:bientot", "fr:peut_etre", "fr:si", "fr:volontiers", "fr:lannee_prochaine", "fr:surtout", "fr:plus_tard", "fr:ensemble"],
                ["fr:ce_weekend"],
                [
                    new("fr-b3-l1-s1", ["fr:demain", "fr:peut_etre", ",", "fr:volontiers", "!"], "Tomorrow maybe, gladly!"),
                    new("fr-b3-l1-s2", ["fr:lannee_prochaine", ",", "fr:bientot", "."], "Next year, soon."),
                ],
                Tips:
                [
                    new(
                        "\"Volontiers\" — the effortless polite yes",
                        "When someone offers you coffee or suggests a plan, replying 'Oui, volontiers !' sounds warm, natural, and genuinely French.",
                        "Tu veux un café ? — Oui, volontiers !"),
                ]),

            new("fr-b3-l2", "fr-b3", LessonKind.Phrases, "Futur & Conditionnel",
                ["fr:je_vais_voir", "fr:je_ferai", "fr:jirai", "fr:je_pourrai", "fr:je_voudrais", "fr:jaimerais", "fr:tu_pourrais", "fr:ce_serait", "fr:on_devrait", "fr:il_vaudrait_mieux", "fr:partir", "fr:reserver", "fr:un_cafe", "fr:en_france", "fr:m_aider", "fr:visiter", "fr:paris", "fr:genial", "fr:tot"],
                ["fr:demain", "fr:bientot", "fr:peut_etre", "fr:si", "fr:volontiers", "fr:lannee_prochaine", "fr:plus_tard", "fr:ensemble", "fr:ce_weekend"],
                [
                    new("fr-b3-l2-s1", ["fr:lannee_prochaine", ",", "fr:jirai", "fr:en_france", "."], "Next year, I will go to France."),
                    new("fr-b3-l2-s2", ["fr:je_voudrais", "fr:un_cafe", ",", "fr:volontiers", "!"], "I would like a coffee, gladly!"),
                    new("fr-b3-l2-s3", ["fr:tu_pourrais", "fr:m_aider", "fr:demain", "?"], "Could you help me tomorrow?"),
                    new("fr-b3-l2-s4", ["fr:ce_serait", "fr:genial", "fr:ensemble", "!"], "It would be awesome together!"),
                    new("fr-b3-l2-s5", ["fr:il_vaudrait_mieux", "fr:partir", "fr:tot", "."], "It would be better to leave early."),
                    new("fr-b3-l2-s6", ["fr:jaimerais", "fr:visiter", "fr:paris", "fr:bientot", "."], "I would love to visit Paris soon."),
                ],
                Tips:
                [
                    new(
                        "One stem, two tenses: Futur & Conditionnel",
                        "Futur simple and Conditionnel share the EXACT same irregular stems (ir-, fer-, pourr-, voudr-, ser-, devr-)! Add -ai/-as/-a for Futur, or -ais/-ais/-ait for Conditionnel.",
                        "j'irai (I will go) · j'irais (I would go) · ce sera / ce serait"),
                    new(
                        "Never put \"will/would\" right after \"si\"",
                        "Just like English, French uses 'si + imparfait → conditionnel' for hypotheticals: 'Si j'avais le temps, j'irais en France.'",
                        "Si j'avais le temps, je viendrais !"),
                ],
                FillBlanks:
                [
                    new("fr-b3-fb1", "L'année prochaine, j'", " en France.", "irai", "aller · futur simple", "Next year, I will go to France.", ["allerai", "vais", "irais"], "Aller has an irregular future stem: ir- → j'irai."),
                    new("fr-b3-fb2", "Tu ", " m'aider demain ?", "pourrais", "pouvoir · conditionnel", "Could you help me tomorrow?", ["pourras", "peux", "pouvais"], "Conditionnel of pouvoir softens requests: tu pourrais / vous pourriez."),
                    new("fr-b3-fb3", "Si j'avais plus de temps, ce ", " génial !", "serait", "être · conditionnel", "If I had more time, it would be awesome!", ["sera", "était", "est"], "Si + imparfait always pairs with conditionnel: ce serait."),
                    new("fr-b3-fb4", "On ", " réserver tôt.", "devrait", "devoir · conditionnel", "We should book early.", ["doit", "devra", "devait"], "'On devrait' = we should (conditionnel of devoir)."),
                ]),

            new("fr-b3-l3", "fr-b3", LessonKind.Practice, "Softening requests & plans",
                ["fr:on_pourrait"],
                ["fr:demain", "fr:bientot", "fr:peut_etre", "fr:si", "fr:volontiers", "fr:plus_tard", "fr:je_vais_voir", "fr:je_ferai", "fr:je_pourrai", "fr:je_voudrais", "fr:jaimerais", "fr:tu_pourrais", "fr:ce_serait", "fr:on_devrait", "fr:il_vaudrait_mieux", "fr:partir", "fr:reserver", "fr:ensemble", "fr:paris", "fr:genial", "fr:tot", "fr:javais", "fr:temps"],
                [
                    new("fr-b3-l3-s1", ["fr:on_pourrait", "fr:reserver", "fr:demain", ",", "fr:ce_serait", "fr:genial", "."], "We could book tomorrow, it would be awesome."),
                    new("fr-b3-l3-s2", ["fr:je_vais_voir", "fr:plus_tard", ",", "fr:peut_etre", "fr:je_pourrai", "fr:venir", "."], "I'll see later, maybe I will be able to come."),
                    new("fr-b3-l3-s3", ["fr:on_devrait", "fr:partir", "fr:tot", "fr:ensemble", "."], "We should leave early together."),
                    new("fr-b3-l3-s4", ["fr:je_ferai", "fr:ca", "fr:demain", "."], "I will do that tomorrow."),
                ],
                FillBlanks:
                [
                    new("fr-b3-fb5", "Demain, je ", " ça plus tard.", "ferai", "faire · futur simple", "Tomorrow, I will do that later.", ["fais", "faisais", "fasse"], "Faire has irregular future stem fer- → je ferai."),
                    new("fr-b3-fb6", "Je ", " un café, s'il vous plaît.", "voudrais", "vouloir · conditionnel", "I would like a coffee, please.", ["veux", "voudrai", "voulais"], "Always use 'je voudrais' (not 'je veux') when ordering!"),
                ],
                Dialogues:
                [
                    new("fr-b3-d1", "Sophie", "👩🏽", "Planning a weekend trip",
                    [
                        new("partner", null, new("fr-b3-d1-t1", ["fr:on_pourrait", "fr:visiter", "fr:paris", "fr:bientot", "?"], "Could we visit Paris soon?")),
                        new("user", "Say gladly! It would be awesome together.", new("fr-b3-d1-t2", ["fr:volontiers", "!", "fr:ce_serait", "fr:genial", "fr:ensemble", "!"], "Gladly! It would be awesome together!")),
                        new("partner", null, new("fr-b3-d1-t3", ["fr:on_devrait", "fr:reserver", "fr:demain", "."], "We should book tomorrow.")),
                        new("user", "Say it would be better to leave early.", new("fr-b3-d1-t4", ["fr:il_vaudrait_mieux", "fr:partir", "fr:tot", "."], "It would be better to leave early.")),
                    ]),
                ]),

            new("fr-b3-l4", "fr-b3", LessonKind.Review, "Plans & conditionnel review",
                [],
                ["fr:demain", "fr:bientot", "fr:peut_etre", "fr:volontiers", "fr:lannee_prochaine", "fr:surtout", "fr:plus_tard", "fr:je_vais_voir", "fr:je_ferai", "fr:jirai", "fr:je_pourrai", "fr:je_voudrais", "fr:jaimerais", "fr:tu_pourrais", "fr:ce_serait", "fr:on_devrait", "fr:il_vaudrait_mieux", "fr:partir", "fr:reserver", "fr:visiter", "fr:paris", "fr:en_france", "fr:ensemble"],
                [
                    new("fr-b3-l4-s1", ["fr:jaimerais", "fr:partir", "fr:en_france", "fr:lannee_prochaine", "."], "I would love to leave for France next year."),
                    new("fr-b3-l4-s2", ["fr:il_vaudrait_mieux", "fr:reserver", "fr:bientot", "."], "It would be better to book soon."),
                    new("fr-b3-l4-s3", ["fr:peut_etre", "fr:je_pourrai", "fr:visiter", "fr:paris", "fr:ce_weekend", "."], "Maybe I will be able to visit Paris this weekend."),
                    new("fr-b3-l4-s4", ["fr:tu_pourrais", "fr:venir", "fr:plus_tard", "?"], "Could you come later?"),
                ],
                FillBlanks:
                [
                    new("fr-b3-fb7", "Il ", " mieux partir tôt.", "vaudrait", "valoir · conditionnel", "It would be better to leave early.", ["vaut", "vaudra", "valait"], "'Il vaudrait mieux + infinitive' is a staple B1/B2 spoken phrase."),
                    new("fr-b3-fb8", "Bientôt, je ", " parler encore mieux.", "pourrai", "pouvoir · futur simple", "Soon, I will be able to speak even better.", ["peux", "pourrais", "pouvais"], "Pouvoir in futur simple has double 'r': je pourrai."),
                ]),
        ]);

    public static readonly BlockDefinition Block4 = new(
        Id: "fr-b4",
        Title: "The fluency pronouns",
        Emoji: "⚡",
        Description: "Stop repeating nouns! Master y, en, le/la/les, and lui/leur — the biggest leap from A2 to fluent French.",
        Lessons:
        [
            new("fr-b4-l1", "fr-b4", LessonKind.Words, "Pronouns & verb prepositions",
                ["fr:y", "fr:en_pron", "fr:lui", "fr:leur", "fr:penser_a", "fr:parler_de", "fr:avoir_besoin_de", "fr:connaitre", "fr:appeler", "fr:envoyer"],
                ["fr:souvent", "fr:demain"],
                [
                    new("fr-b4-l1-s1", ["fr:penser_a", ",", "fr:parler_de", "."], "To think about, to talk about."),
                    new("fr-b4-l1-s2", ["fr:connaitre", ",", "fr:appeler", ",", "fr:envoyer", "."], "To know, to call, to send."),
                ],
                Tips:
                [
                    new(
                        "The golden shortcut: à → y, de → en",
                        "Memorize the preposition with the verb! Anything with 'à + place/thing' becomes 'y' (penser à → j'y pense). Anything with 'de + thing' or a quantity becomes 'en' (avoir besoin de → j'en ai besoin).",
                        "Tu penses au projet ? → Oui, j'y pense ! · Tu as besoin de café ? → Oui, j'en ai besoin !"),
                ]),

            new("fr-b4-l2", "fr-b4", LessonKind.Phrases, "Putting pronouns in place",
                ["fr:jy_vais", "fr:jy_pense", "fr:jen_ai", "fr:jen_ai_besoin", "fr:jen_veux", "fr:on_en_parle", "fr:je_le_connais", "fr:je_la_vois", "fr:je_lui_parle", "fr:je_lui_envoie", "fr:je_leur_dis", "fr:un_message", "fr:le_projet", "fr:cette_idee", "fr:tout_de_suite", "fr:ne_plus", "fr:je", "fr:oui", "fr:non"],
                ["fr:souvent", "fr:demain", "fr:plus_tard", "fr:bien", "fr:merci", "fr:en_fait", "fr:aujourdhui"],
                [
                    new("fr-b4-l2-s1", ["fr:oui", ",", "fr:jy_vais", "fr:demain", "."], "Yes, I'm going there tomorrow."),
                    new("fr-b4-l2-s2", ["fr:jy_pense", "fr:souvent", "."], "I think about it often."),
                    new("fr-b4-l2-s3", ["fr:en_fait", ",", "fr:jen_ai_besoin", "fr:aujourdhui", "."], "Actually, I need it today."),
                    new("fr-b4-l2-s4", ["fr:on_en_parle", "fr:plus_tard", "."], "We'll talk about it later."),
                    new("fr-b4-l2-s5", ["fr:je_le_connais", "fr:bien", "."], "I know him well."),
                    new("fr-b4-l2-s6", ["fr:je_lui_envoie", "fr:un_message", "fr:tout_de_suite", "."], "I'm sending him/her a message right away."),
                ],
                Tips:
                [
                    new(
                        "Direct (le/la/les) vs. Indirect (lui/leur)",
                        "If a verb connects directly to a person (connaître quelqu'un, voir quelqu'un, appeler quelqu'un), use le/la/les. If it needs 'à' (parler à, envoyer à, dire à), use lui/leur!",
                        "Je le connais · Je lui parle · Je leur dis (never 'leurs'!)"),
                ],
                FillBlanks:
                [
                    new("fr-b4-fb1", "Tu vas à Paris ? — Oui, j'", " vais demain !", "y", "pronoun for 'à Paris'", "Are you going to Paris? — Yes, I'm going there tomorrow!", ["en", "le", "lui"], "Places with 'à' are replaced by 'y': j'y vais."),
                    new("fr-b4-fb2", "Tu as besoin de café ? — Oui, j'", " ai besoin.", "en", "pronoun for 'de café'", "Do you need coffee? — Yes, I need some.", ["y", "le", "lui"], "'Avoir besoin de' takes 'de' → replaced by 'en'."),
                    new("fr-b4-fb3", "Tu parles à Marie ? — Oui, je ", " parle souvent.", "lui", "indirect pronoun (à Marie)", "Do you talk to Marie? — Yes, I talk to her often.", ["la", "elle", "y"], "'Parler à' + person takes 'lui' (for both him and her!)."),
                    new("fr-b4-fb4", "Tu connais Lucas ? — Oui, je ", " connais bien.", "le", "direct pronoun (Lucas)", "Do you know Lucas? — Yes, I know him well.", ["lui", "y", "en"], "'Connaître' takes a direct object (no 'à') → 'je le connais'."),
                ]),

            new("fr-b4-l3", "fr-b4", LessonKind.Practice, "Mastering y, en, lui & leur",
                ["fr:tu_y_vas"],
                ["fr:jy_vais", "fr:jy_pense", "fr:jen_ai", "fr:jen_ai_besoin", "fr:jen_veux", "fr:on_en_parle", "fr:je_le_connais", "fr:je_la_vois", "fr:je_lui_parle", "fr:je_lui_envoie", "fr:je_leur_dis", "fr:un_message", "fr:le_projet", "fr:cette_idee", "fr:tout_de_suite", "fr:ne_plus", "fr:je", "fr:oui", "fr:non", "fr:souvent", "fr:demain", "fr:plus_tard", "fr:merci"],
                [
                    new("fr-b4-l3-s1", ["fr:je", "fr:ne_plus", ",", "fr:jen_veux", "fr:merci", "."], "I don't have any left, I want some thanks."),
                    new("fr-b4-l3-s2", ["fr:je_la_vois", "fr:demain", ",", "fr:je_lui_parle", "fr:souvent", "."], "I'm seeing her tomorrow, I talk to her often."),
                    new("fr-b4-l3-s3", ["fr:je_leur_dis", "fr:tout_de_suite", "."], "I'll tell them right away."),
                    new("fr-b4-l3-s4", ["fr:oui", ",", "fr:on_en_parle", "fr:souvent", "."], "Yes, we talk about it often."),
                ],
                FillBlanks:
                [
                    new("fr-b4-fb5", "Tu penses à cette idée ? — Oui, j'", " pense tout le temps.", "y", "pronoun for 'à cette idée'", "Are you thinking about this idea? — Yes, I think about it all the time.", ["en", "la", "lui"], "'Penser à' + thing → replaced by 'y'."),
                    new("fr-b4-fb6", "Tu écris à tes amis ? — Oui, je ", " envoie un message.", "leur", "indirect plural (à tes amis)", "Are you writing to your friends? — Yes, I'm sending them a message.", ["les", "lui", "eux"], "'Envoyer à' + plural people → 'leur' (never 'leurs' before a verb)."),
                ],
                Dialogues:
                [
                    new("fr-b4-d1", "Thomas", "👨🏼", "Fast spoken replies",
                    [
                        new("partner", null, new("fr-b4-d1-t1", ["fr:salut", "!", "fr:tu_y_vas", "fr:demain", "?"], "Hey! Are you going there tomorrow?")),
                        new("user", "Say yes, you're going there tomorrow.", new("fr-b4-d1-t2", ["fr:oui", ",", "fr:jy_vais", "fr:demain", "."], "Yes, I'm going there tomorrow.")),
                        new("partner", null, new("fr-b4-d1-t3", ["fr:super", "!", "fr:on_en_parle", "fr:plus_tard", "?"], "Great! Shall we talk about it later?")),
                        new("user", "Say yes, you'll send him a message right away.", new("fr-b4-d1-t4", ["fr:oui", ",", "fr:je_lui_envoie", "fr:un_message", "fr:tout_de_suite", "."], "Yes, I'll send him/her a message right away.")),
                    ]),
                ]),

            new("fr-b4-l4", "fr-b4", LessonKind.Review, "Fluency pronouns review",
                [],
                ["fr:y", "fr:en_pron", "fr:lui", "fr:leur", "fr:jy_vais", "fr:jy_pense", "fr:jen_ai", "fr:jen_ai_besoin", "fr:on_en_parle", "fr:je_le_connais", "fr:je_la_vois", "fr:je_lui_parle", "fr:je_lui_envoie", "fr:je_leur_dis", "fr:un_message", "fr:tout_de_suite", "fr:ne_plus", "fr:je", "fr:oui", "fr:non"],
                [
                    new("fr-b4-l4-s1", ["fr:non", ",", "fr:je", "fr:ne_plus", "."], "No, I don't have any left."),
                    new("fr-b4-l4-s2", ["fr:je_lui_parle", "fr:aujourdhui", ",", "fr:jy_pense", "."], "I'll talk to him/her today, I'm thinking about it."),
                    new("fr-b4-l4-s3", ["fr:jen_ai_besoin", "fr:tout_de_suite", "."], "I need it right away."),
                    new("fr-b4-l4-s4", ["fr:je_le_connais", ",", "fr:je_lui_envoie", "fr:un_message", "."], "I know him, I'll send him a message."),
                ],
                FillBlanks:
                [
                    new("fr-b4-fb7", "Tu as des questions ? — Non, je n'", " ai plus.", "en", "quantity after 'ne ... plus'", "Do you have questions? — No, I don't have any left.", ["y", "les", "leur"], "'Des questions' (indefinite quantity) → replaced by 'en'."),
                    new("fr-b4-fb8", "Tu appelles Paul ? — Oui, je l'", " tout de suite.", "appelle", "appeler · présent", "Are you calling Paul? — Yes, I'm calling him right away.", ["appeles", "appel", "appelé"], "'Appeler' takes a direct object (le → l') and doubles the 'l' in 'j'appelle'."),
                ]),
        ]);
}
