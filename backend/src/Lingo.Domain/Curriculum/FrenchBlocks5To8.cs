namespace Lingo.Domain.Curriculum;

public static class FrenchBlocks5To8
{
    public static readonly BlockDefinition Block5 = new(
        Id: "fr-b5",
        Title: "Opinions, nuance & subjonctif",
        Emoji: "💭",
        Description: "Express subtle opinions, disagree gracefully, and use the high-frequency subjonctif triggers natives say every day.",
        Lessons:
        [
            new("fr-b5-l1", "fr-b5", LessonKind.Words, "Nuance & debate connectors",
                ["fr:a_mon_avis", "fr:ca_depend", "fr:pourtant", "fr:malgre", "fr:alors_que", "fr:grace_a", "fr:au_lieu_de", "fr:heureusement"],
                ["fr:par_contre", "fr:franchement"],
                [
                    new("fr-b5-l1-s1", ["fr:a_mon_avis", ",", "fr:ca_depend", "."], "In my opinion, it depends."),
                    new("fr-b5-l1-s2", ["fr:pourtant", ",", "fr:heureusement", "."], "Yet, fortunately."),
                ],
                Tips:
                [
                    new(
                        "\"Grâce à\" (positive) vs. \"à cause de\" (negative)",
                        "Use 'grâce à' when the outcome is good ('grâce à toi' = thanks to you), and 'à cause de' when blaming something negative.",
                        "Grâce à la pratique, je parle mieux !"),
                ]),

            new("fr-b5-l2", "fr-b5", LessonKind.Phrases, "Core subjonctif in action",
                ["fr:il_faut_que", "fr:je_pense_que", "fr:je_ne_pense_pas_que", "fr:bien_que", "fr:pour_que", "fr:ce_soit", "fr:je_fasse", "fr:jaille", "fr:on_puisse", "fr:je_sois", "fr:daccord", "fr:tu_as_raison", "fr:different", "fr:possible", "fr:important", "fr:facile", "fr:difficile", "fr:attention", "fr:discuter"],
                ["fr:a_mon_avis", "fr:ca_depend", "fr:pourtant", "fr:heureusement", "fr:cest", "fr:mais", "fr:ensemble", "fr:en_ville", "fr:parler"],
                [
                    new("fr-b5-l2-s1", ["fr:a_mon_avis", ",", "fr:cest", "fr:important", "."], "In my opinion, it's important."),
                    new("fr-b5-l2-s2", ["fr:je_ne_pense_pas_que", "fr:ce_soit", "fr:facile", "."], "I don't think that it's easy."),
                    new("fr-b5-l2-s3", ["fr:il_faut_que", "fr:je_fasse", "fr:attention", "."], "I have to be careful."),
                    new("fr-b5-l2-s4", ["fr:il_faut_que", "fr:jaille", "fr:en_ville", "."], "I have to go downtown."),
                    new("fr-b5-l2-s5", ["fr:bien_que", "fr:ce_soit", "fr:difficile", ",", "fr:cest", "fr:possible", "."], "Although it's difficult, it's possible."),
                    new("fr-b5-l2-s6", ["fr:tu_as_raison", ",", "fr:je_pense_que", "fr:cest", "fr:different", "."], "You're right, I think it's different."),
                ],
                Tips:
                [
                    new(
                        "You only need 5 irregular subjonctif verbs to cover 80% of speech",
                        "Master 'sois/soit' (être), 'aie/ait' (avoir), 'fasse' (faire), 'aille' (aller), and 'puisse' (pouvoir). Pair them with 'il faut que', 'bien que', and 'je ne pense pas que'!",
                        "Il faut que j'aille · Il faut que je fasse · Je ne pense pas que ce soit..."),
                    new(
                        "\"Je pense que\" (indicatif) vs. \"Je ne pense pas que\" (subjonctif)",
                        "Affirmative 'je pense que' states a belief → normal tense ('je pense que c'est bien'). Negating it introduces doubt → subjonctif ('je ne pense pas que ce soit bien')!",
                        "Je pense que c'est possible · Je ne pense pas que ce soit possible"),
                ],
                FillBlanks:
                [
                    new("fr-b5-fb1", "Il faut que je ", " attention.", "fasse", "faire · subjonctif", "I have to be careful.", ["fais", "ferai", "fait"], "'Il faut que' triggers the subjonctif: faire → que je fasse."),
                    new("fr-b5-fb2", "Je ne pense pas que ce ", " facile.", "soit", "être · subjonctif", "I don't think that it's easy.", ["est", "sera", "était"], "Negative 'je ne pense pas que' triggers subjonctif: être → que ce soit."),
                    new("fr-b5-fb3", "Il faut que j'", " en ville demain.", "aille", "aller · subjonctif", "I have to go downtown tomorrow.", ["vais", "irai", "allais"], "Aller in subjonctif: que j'aille, que tu ailles, qu'il aille."),
                    new("fr-b5-fb4", "Je pense que c'", " une bonne idée.", "est", "être · indicatif (affirmative)", "I think it's a good idea.", ["soit", "être", "sois"], "Affirmative 'je pense que' stays in normal indicative: c'est!"),
                ]),

            new("fr-b5-l3", "fr-b5", LessonKind.Practice, "Debating with nuance",
                ["fr:la_situation", "fr:raison"],
                ["fr:a_mon_avis", "fr:ca_depend", "fr:pourtant", "fr:malgre", "fr:heureusement", "fr:il_faut_que", "fr:je_pense_que", "fr:je_ne_pense_pas_que", "fr:bien_que", "fr:pour_que", "fr:ce_soit", "fr:on_puisse", "fr:daccord", "fr:tu_as_raison", "fr:possible", "fr:important", "fr:difficile", "fr:discuter", "fr:ensemble", "fr:cest", "fr:mais"],
                [
                    new("fr-b5-l3-s1", ["fr:malgre", "fr:la_situation", ",", "fr:cest", "fr:possible", "."], "Despite the situation, it's possible."),
                    new("fr-b5-l3-s2", ["fr:il_faut_que", "fr:on_puisse", "fr:discuter", "fr:ensemble", "."], "We need to be able to discuss together."),
                    new("fr-b5-l3-s3", ["fr:ca_depend", ",", "fr:mais", "fr:je_pense_que", "fr:tu_as_raison", "."], "It depends, but I think you're right."),
                    new("fr-b5-l3-s4", ["fr:heureusement", ",", "fr:cest", "fr:possible", "fr:maintenant", "."], "Fortunately, it's possible now."),
                ],
                FillBlanks:
                [
                    new("fr-b5-fb5", "Pour qu'on ", " discuter tranquillement.", "puisse", "pouvoir · subjonctif", "So that we can chat calmly.", ["peut", "pourra", "pouvait"], "'Pour que' always triggers subjonctif: pouvoir → qu'on puisse."),
                    new("fr-b5-fb6", "Bien que ce ", " difficile, j'essaie.", "soit", "être · subjonctif", "Although it's difficult, I'm trying.", ["est", "sera", "était"], "'Bien que' always triggers subjonctif → bien que ce soit."),
                ],
                Dialogues:
                [
                    new("fr-b5-d1", "Claire", "👩🏻‍💼", "Friendly debate",
                    [
                        new("partner", null, new("fr-b5-d1-t1", ["fr:a_mon_avis", ",", "fr:la_situation", "fr:cest", "fr:difficile", "."], "In my opinion, the situation is difficult.")),
                        new("user", "Say you're right, although it's difficult, it's possible.", new("fr-b5-d1-t2", ["fr:tu_as_raison", ",", "fr:bien_que", "fr:ce_soit", "fr:difficile", ",", "fr:cest", "fr:possible", "."], "You're right, although it's difficult, it's possible.")),
                        new("partner", null, new("fr-b5-d1-t3", ["fr:daccord", ",", "fr:on_peut", "fr:discuter", "fr:ensemble", "."], "Agreed, we can discuss together.")),
                        new("user", "Say we need to be able to discuss together.", new("fr-b5-d1-t4", ["fr:il_faut_que", "fr:on_puisse", "fr:discuter", "fr:ensemble", "."], "We need to be able to discuss together.")),
                    ]),
                ]),

            new("fr-b5-l4", "fr-b5", LessonKind.Review, "Opinions & subjonctif review",
                [],
                ["fr:a_mon_avis", "fr:ca_depend", "fr:pourtant", "fr:malgre", "fr:alors_que", "fr:grace_a", "fr:au_lieu_de", "fr:heureusement", "fr:il_faut_que", "fr:je_pense_que", "fr:je_ne_pense_pas_que", "fr:bien_que", "fr:ce_soit", "fr:je_fasse", "fr:jaille", "fr:on_puisse", "fr:tu_as_raison", "fr:daccord", "fr:possible", "fr:important", "fr:difficile", "fr:attention", "fr:la_situation"],
                [
                    new("fr-b5-l4-s1", ["fr:a_mon_avis", ",", "fr:il_faut_que", "fr:je_fasse", "fr:attention", "."], "In my opinion, I have to be careful."),
                    new("fr-b5-l4-s2", ["fr:je_ne_pense_pas_que", "fr:ce_soit", "fr:possible", "."], "I don't think that it's possible."),
                    new("fr-b5-l4-s3", ["fr:pourtant", ",", "fr:tu_as_raison", "."], "Yet, you're right."),
                    new("fr-b5-l4-s4", ["fr:daccord", ",", "fr:il_faut_que", "fr:jaille", "fr:maintenant", "."], "Okay, I have to go now."),
                ],
                FillBlanks:
                [
                    new("fr-b5-fb7", "Il faut que je ", " prêt demain.", "sois", "être · subjonctif (je)", "I have to be ready tomorrow.", ["suis", "serai", "étais"], "Être in subjonctif: que je sois, que tu sois, qu'il soit."),
                    new("fr-b5-fb8", "Bien que j'", " beaucoup de travail, je viens.", "aie", "avoir · subjonctif (je)", "Although I have a lot of work, I'm coming.", ["ai", "aurai", "avais"], "Avoir in subjonctif: que j'aie, que tu aies, qu'il ait."),
                ]),
        ]);

    public static readonly BlockDefinition Block6 = new(
        Id: "fr-b6",
        Title: "Work, tech & everyday routine",
        Emoji: "💻",
        Description: "Talk naturally about your workday, remote work, software projects, meetings, and daily rhythm.",
        Lessons:
        [
            new("fr-b6-l1", "fr-b6", LessonKind.Words, "Work & daily life",
                ["fr:le_boulot", "fr:la_reunion", "fr:lequipe", "fr:le_delai", "fr:le_teletravail", "fr:lapplication", "fr:la_journee", "fr:la_pause", "fr:le_matin", "fr:le_soir"],
                ["fr:aujourdhui", "fr:demain"],
                [
                    new("fr-b6-l1-s1", ["fr:le_boulot", ",", "fr:la_reunion", ",", "fr:lequipe", "."], "Work, the meeting, the team."),
                    new("fr-b6-l1-s2", ["fr:le_matin", ",", "fr:la_pause", ",", "fr:le_soir", "."], "The morning, the break, the evening."),
                ],
                Tips:
                [
                    new(
                        "\"Le boulot\" vs. \"le travail\"",
                        "In spoken French among colleagues and friends, 'le boulot' is far more common than 'le travail' — totally natural and not overly slangy.",
                        "J'ai beaucoup de boulot en ce moment !"),
                    new(
                        "\"Jour\" vs. \"Journée\"",
                        "Use 'jour' when counting (trois jours), and 'journée' when talking about how the day felt or went (une bonne journée, toute la journée).",
                        "Bonne journée ! · La journée était longue."),
                ]),

            new("fr-b6-l2", "fr-b6", LessonKind.Phrases, "Talking about your workday",
                ["fr:travailler", "fr:avancer", "fr:terminer", "fr:regler", "fr:un_probleme", "fr:une_solution", "fr:en_ce_moment", "fr:deborde", "fr:efficace", "fr:simple", "fr:vite", "fr:je_travaille", "fr:en_teletravail", "fr:on_a_regle", "fr:je_me_leve", "fr:je_suis_en_train_de", "fr:trouver", "fr:avec", "fr:sur"],
                ["fr:le_boulot", "fr:la_reunion", "fr:lequipe", "fr:lapplication", "fr:le_matin", "fr:je_suis", "fr:aujourdhui", "fr:tot", "fr:cest", "fr:tres"],
                [
                    new("fr-b6-l2-s1", ["fr:aujourdhui", ",", "fr:je_suis", "fr:en_teletravail", "."], "Today, I'm working from home."),
                    new("fr-b6-l2-s2", ["fr:je_travaille", "fr:sur", "fr:lapplication", "fr:avec", "fr:lequipe", "."], "I'm working on the app with the team."),
                    new("fr-b6-l2-s3", ["fr:on_a_regle", "fr:un_probleme", "fr:vite", "."], "We fixed a problem quickly."),
                    new("fr-b6-l2-s4", ["fr:en_ce_moment", ",", "fr:je_suis", "fr:deborde", "."], "Right now, I'm swamped."),
                    new("fr-b6-l2-s5", ["fr:je_suis_en_train_de", "fr:trouver", "fr:une_solution", "fr:simple", "."], "I am in the middle of finding a simple solution."),
                    new("fr-b6-l2-s6", ["fr:je_me_leve", "fr:tot", "fr:le_matin", "."], "I get up early in the morning."),
                ],
                Tips:
                [
                    new(
                        "How to say \"I am -ing right now\": être en train de",
                        "French has no -ing verb form. When you want to emphasize an action happening right this second, use 'être en train de + infinitive'.",
                        "Je suis en train de terminer le projet. (I'm in the middle of finishing the project.)"),
                    new(
                        "\"Un problème\" is masculine!",
                        "Most Greek-origin nouns ending in -ème (un problème, un système, un thème) are masculine even though they end in -e.",
                        "un problème · le système"),
                ],
                FillBlanks:
                [
                    new("fr-b6-fb1", "Le matin, je ", " tôt.", "me lève", "se lever · présent", "In the morning, I get up early.", ["lève", "se lève", "me lever"], "Reflexive verbs match the subject: je me lève, tu te lèves, il se lève."),
                    new("fr-b6-fb2", "Je suis ", " travailler sur l'application.", "en train de", "progressive ('in the middle of')", "I'm in the middle of working on the app.", ["en train à", "pour", "de"], "Always 'être en train de + infinitive'."),
                    new("fr-b6-fb3", "Hier, on a ", " un gros problème.", "réglé", "régler · passé composé", "Yesterday, we fixed a big problem.", ["régler", "réglais", "règle"], "Regular -er past participles end in -é: réglé."),
                    new("fr-b6-fb4", "En ce moment, j'ai ", " problème technique.", "un", "gender of 'problème'", "Right now, I have a technical problem.", ["une", "la", "de la"], "'Problème' is masculine: un problème."),
                ]),

            new("fr-b6-l3", "fr-b6", LessonKind.Practice, "Standups, tech & routine",
                [],
                ["fr:le_boulot", "fr:la_reunion", "fr:lequipe", "fr:le_delai", "fr:lapplication", "fr:la_pause", "fr:travailler", "fr:avancer", "fr:terminer", "fr:regler", "fr:un_probleme", "fr:une_solution", "fr:en_ce_moment", "fr:deborde", "fr:efficace", "fr:simple", "fr:vite", "fr:je_travaille", "fr:en_teletravail", "fr:on_a_regle", "fr:je_suis_en_train_de", "fr:trouver", "fr:avec", "fr:sur", "fr:on_peut", "fr:je_dois", "fr:cest", "fr:tres"],
                [
                    new("fr-b6-l3-s1", ["fr:je_dois", "fr:terminer", "fr:lapplication", "fr:vite", "."], "I have to finish the app quickly."),
                    new("fr-b6-l3-s2", ["fr:cest", "fr:tres", "fr:efficace", "fr:avec", "fr:lequipe", "."], "It's very efficient with the team."),
                    new("fr-b6-l3-s3", ["fr:on_peut", "fr:avancer", "fr:sur", "fr:le_projet", "fr:aujourdhui", "."], "We can make progress on the project today."),
                    new("fr-b6-l3-s4", ["fr:je_suis_en_train_de", "fr:regler", "fr:un_probleme", "."], "I am in the middle of fixing a problem."),
                ],
                FillBlanks:
                [
                    new("fr-b6-fb5", "Il faut qu'on ", " sur le projet aujourd'hui.", "avance", "avancer · subjonctif", "We need to make progress on the project today.", ["avancera", "avançait", "avancé"], "For regular -er verbs, subjonctif with je/tu/il/on looks just like present indicative!"),
                    new("fr-b6-fb6", "Aujourd'hui, je suis ", " télétravail.", "en", "preposition with 'télétravail'", "Today, I'm working remotely.", ["au", "dans", "sur"], "French says 'être en télétravail' (no article)."),
                ],
                Dialogues:
                [
                    new("fr-b6-d1", "Hugo", "👨🏻‍💻", "Morning coffee with a coworker",
                    [
                        new("partner", null, new("fr-b6-d1-t1", ["fr:salut", "!", "fr:ca_va", "fr:le_boulot", "fr:en_ce_moment", "?"], "Hey! How's work going these days?")),
                        new("user", "Say today you're working remotely, and you're working on the app.", new("fr-b6-d1-t2", ["fr:aujourdhui", ",", "fr:je_suis", "fr:en_teletravail", ",", "fr:je_travaille", "fr:sur", "fr:lapplication", "."], "Today I'm working remotely, I'm working on the app.")),
                        new("partner", null, new("fr-b6-d1-t3", ["fr:super", "!", "fr:cest", "fr:efficace", "!"], "Awesome! That's efficient!")),
                        new("user", "Say yes, we fixed a problem quickly!", new("fr-b6-d1-t4", ["fr:oui", ",", "fr:on_a_regle", "fr:un_probleme", "fr:vite", "!"], "Yes, we fixed a problem quickly!")),
                    ]),
                ]),

            new("fr-b6-l4", "fr-b6", LessonKind.Review, "Work & routine review",
                [],
                ["fr:le_boulot", "fr:la_reunion", "fr:lequipe", "fr:lapplication", "fr:la_journee", "fr:la_pause", "fr:le_matin", "fr:le_soir", "fr:en_ce_moment", "fr:deborde", "fr:efficace", "fr:simple", "fr:vite", "fr:je_travaille", "fr:en_teletravail", "fr:on_a_regle", "fr:je_me_leve", "fr:je_suis_en_train_de", "fr:trouver", "fr:terminer", "fr:un_probleme", "fr:une_solution", "fr:avec", "fr:sur"],
                [
                    new("fr-b6-l4-s1", ["fr:je_me_leve", "fr:tot", ",", "fr:je_suis", "fr:efficace", "fr:le_matin", "."], "I get up early, I'm efficient in the morning."),
                    new("fr-b6-l4-s2", ["fr:en_ce_moment", ",", "fr:je_travaille", "fr:sur", "fr:lapplication", "."], "Right now, I'm working on the app."),
                    new("fr-b6-l4-s3", ["fr:on_a_regle", "fr:un_probleme", "fr:avec", "fr:une_solution", "fr:simple", "."], "We fixed a problem with a simple solution."),
                    new("fr-b6-l4-s4", ["fr:je_suis_en_train_de", "fr:terminer", "fr:maintenant", "."], "I'm in the middle of finishing now."),
                ],
                FillBlanks:
                [
                    new("fr-b6-fb7", "Nous avons eu une très bonne ", " de travail.", "journée", "jour vs journée", "We had a very good workday.", ["jour", "jours", "matin"], "Use 'journée' when describing the quality/duration of a day."),
                    new("fr-b6-fb8", "J'ai réussi ", " régler le problème.", "à", "réussir + preposition", "I managed to fix the problem.", ["de", "pour", "en"], "'Réussir à + infinitive' = to manage / succeed in doing something."),
                ]),
        ]);

    public static readonly BlockDefinition Block7 = new(
        Id: "fr-b7",
        Title: "Socializing, food & travel",
        Emoji: "🍷",
        Description: "Book tables, recommend neighborhoods, order with confidence, and navigate French cities like a local.",
        Lessons:
        [
            new("fr-b7-l1", "fr-b7", LessonKind.Words, "Dining & travel essentials",
                ["fr:le_resto", "fr:la_table", "fr:laddition", "fr:le_plat", "fr:un_verre", "fr:le_billet", "fr:la_gare", "fr:le_quartier", "fr:le_voyage", "fr:lambiance"],
                ["fr:paris", "fr:le_train"],
                [
                    new("fr-b7-l1-s1", ["fr:le_resto", ",", "fr:le_plat", ",", "fr:lambiance", "."], "The restaurant, the dish, the vibe."),
                    new("fr-b7-l1-s2", ["fr:le_billet", ",", "fr:la_gare", ",", "fr:le_voyage", "."], "The ticket, the train station, the trip."),
                ],
                Tips:
                [
                    new(
                        "Polite café & restaurant magic words",
                        "Always open with 'Bonjour !' before asking anything, use 'Je voudrais...' (never 'Je veux'), and finish with 's'il vous plaît'.",
                        "Bonjour ! Une table pour deux, s'il vous plaît."),
                ]),

            new("fr-b7-l2", "fr-b7", LessonKind.Phrases, "Going out & recommending",
                ["fr:gouter", "fr:commander", "fr:partager", "fr:recommander", "fr:profiter_de", "fr:decouvrir", "fr:delicieux", "fr:sympa", "fr:pas_loin", "fr:a_pied", "fr:complet", "fr:libre", "fr:prendre_un_verre", "fr:une_table", "fr:pour_deux", "fr:sil_vous_plait", "fr:ce_soir", "fr:dans", "fr:ce_quartier", "fr:on_y_va"],
                ["fr:le_resto", "fr:laddition", "fr:le_plat", "fr:le_billet", "fr:la_gare", "fr:lambiance", "fr:je_voudrais", "fr:on_pourrait", "fr:cest", "fr:tres", "fr:reserver"],
                [
                    new("fr-b7-l2-s1", ["fr:je_voudrais", "fr:reserver", "fr:une_table", "fr:pour_deux", "fr:ce_soir", "."], "I would like to book a table for two tonight."),
                    new("fr-b7-l2-s2", ["fr:laddition", ",", "fr:sil_vous_plait", "!"], "The bill, please!"),
                    new("fr-b7-l2-s3", ["fr:on_pourrait", "fr:prendre_un_verre", "fr:dans", "fr:ce_quartier", "?"], "Could we grab a drink in this neighborhood?"),
                    new("fr-b7-l2-s4", ["fr:le_plat", "fr:cest", "fr:delicieux", ",", "fr:lambiance", "fr:cest", "fr:sympa", "."], "The dish is delicious, the vibe is nice."),
                    new("fr-b7-l2-s5", ["fr:la_gare", "fr:cest", "fr:pas_loin", "fr:a_pied", "."], "The train station isn't far on foot."),
                    new("fr-b7-l2-s6", ["fr:on_y_va", "fr:a_pied", "!"], "Let's go on foot!"),
                ],
                Tips:
                [
                    new(
                        "Partitive articles for food & drink: du / de la / des",
                        "When English omits 'some' ('I'm having wine / water / bread'), French MUST include du (masc.), de la (fem.), de l' (vowel), or des (plural)!",
                        "Je voudrais du vin, de l'eau et du pain."),
                    new(
                        "\"Depuis\" (still going) vs. \"Pendant\" (finished duration)",
                        "Use 'depuis' + present tense for something that started in the past and is STILL true now: 'Je suis à Paris depuis deux jours.'",
                        "Je vis ici depuis trois ans. (I have lived here for 3 years.)"),
                ],
                FillBlanks:
                [
                    new("fr-b7-fb1", "Je voudrais ", " vin rouge, s'il vous plaît.", "du", "partitive (masc. 'le vin')", "I would like some red wine, please.", ["de la", "des", "le"], "Masculine food/drink quantity → 'du' (de + le)."),
                    new("fr-b7-fb2", "Je suis à Paris ", " trois jours.", "depuis", "ongoing duration ('for/since')", "I have been in Paris for three days (and still am).", ["pendant", "pour", "il y a"], "'Depuis' + present tense expresses duration continuing into the present!"),
                    new("fr-b7-fb3", "On ", " d'arriver à la gare !", "vient", "venir de · recent past", "We just arrived at the train station!", ["va", "est", "a"], "'Venir de + infinitive' = to have just done something!"),
                    new("fr-b7-fb4", "Le resto est ", " ce soir.", "complet", "fully booked (masc.)", "The restaurant is fully booked tonight.", ["complète", "libre", "loin"], "'Le resto' is masculine → complet."),
                ]),

            new("fr-b7-l3", "fr-b7", LessonKind.Practice, "Ordering, inviting & exploring",
                [],
                ["fr:le_resto", "fr:laddition", "fr:le_plat", "fr:le_billet", "fr:la_gare", "fr:le_quartier", "fr:le_voyage", "fr:lambiance", "fr:gouter", "fr:commander", "fr:partager", "fr:recommander", "fr:decouvrir", "fr:delicieux", "fr:sympa", "fr:pas_loin", "fr:a_pied", "fr:libre", "fr:prendre_un_verre", "fr:une_table", "fr:pour_deux", "fr:sil_vous_plait", "fr:ce_soir", "fr:dans", "fr:ce_quartier", "fr:on_y_va", "fr:on_peut", "fr:jaimerais"],
                [
                    new("fr-b7-l3-s1", ["fr:jaimerais", "fr:decouvrir", "fr:ce_quartier", "fr:a_pied", "."], "I would love to discover this neighborhood on foot."),
                    new("fr-b7-l3-s2", ["fr:on_peut", "fr:partager", "fr:le_plat", "?"], "Can we share the dish?"),
                    new("fr-b7-l3-s3", ["fr:je_voudrais", "fr:commander", "fr:maintenant", ",", "fr:sil_vous_plait", "."], "I would like to order now, please."),
                    new("fr-b7-l3-s4", ["fr:le_resto", "fr:dans", "fr:ce_quartier", ",", "fr:cest", "fr:tres", "fr:sympa", "!"], "The restaurant in this neighborhood, it's very nice!"),
                ],
                FillBlanks:
                [
                    new("fr-b7-fb5", "Est-ce que je pourrais avoir ", " eau, s'il vous plaît ?", "de l'", "partitive before vowel ('l'eau')", "Could I have some water, please?", ["du", "de la", "des"], "Before a vowel or silent h, partitive becomes de l'."),
                    new("fr-b7-fb6", "Je viens de ", " mon billet de train.", "réserver", "venir de + infinitive", "I just booked my train ticket.", ["réservé", "réserve", "réserverai"], "'Venir de' is always followed by the infinitive: je viens de réserver."),
                ],
                Dialogues:
                [
                    new("fr-b7-d1", "Manon", "👩🏻", "Evening out in Paris",
                    [
                        new("partner", null, new("fr-b7-d1-t1", ["fr:salut", "!", "fr:on_pourrait", "fr:prendre_un_verre", "fr:ce_soir", "?"], "Hey! Could we grab a drink tonight?")),
                        new("user", "Say gladly! Let's go on foot.", new("fr-b7-d1-t2", ["fr:volontiers", "!", "fr:on_y_va", "fr:a_pied", "!"], "Gladly! Let's go on foot!")),
                        new("partner", null, new("fr-b7-d1-t3", ["fr:le_resto", "fr:dans", "fr:ce_quartier", ",", "fr:cest", "fr:pas_loin", "."], "The restaurant in this neighborhood isn't far.")),
                        new("user", "Say you'd like to book a table for two tonight.", new("fr-b7-d1-t4", ["fr:je_voudrais", "fr:reserver", "fr:une_table", "fr:pour_deux", "fr:ce_soir", "."], "I would like to book a table for two tonight.")),
                    ]),
                ]),

            new("fr-b7-l4", "fr-b7", LessonKind.Review, "Food & travel review",
                [],
                ["fr:le_resto", "fr:la_table", "fr:laddition", "fr:le_plat", "fr:un_verre", "fr:le_billet", "fr:la_gare", "fr:le_quartier", "fr:le_voyage", "fr:lambiance", "fr:gouter", "fr:commander", "fr:partager", "fr:decouvrir", "fr:delicieux", "fr:sympa", "fr:pas_loin", "fr:a_pied", "fr:prendre_un_verre", "fr:sil_vous_plait", "fr:ce_soir", "fr:on_y_va"],
                [
                    new("fr-b7-l4-s1", ["fr:jaimerais", "fr:gouter", "fr:le_plat", ",", "fr:cest", "fr:delicieux", "!"], "I'd love to taste the dish, it's delicious!"),
                    new("fr-b7-l4-s2", ["fr:la_gare", "fr:cest", "fr:pas_loin", ",", "fr:on_y_va", "fr:a_pied", "."], "The station isn't far, let's walk there."),
                    new("fr-b7-l4-s3", ["fr:on_pourrait", "fr:partager", "fr:laddition", "."], "We could split the bill."),
                    new("fr-b7-l4-s4", ["fr:jai_pris", "fr:le_billet", "fr:hier", "."], "I bought/took the ticket yesterday."),
                ],
                FillBlanks:
                [
                    new("fr-b7-fb7", "On a profité ", " soleil toute la journée.", "du", "profiter de + le soleil", "We enjoyed the sun all day long.", ["au", "le", "des"], "'Profiter de' + 'le' contracts to 'du'."),
                    new("fr-b7-fb8", "J'ai voyagé en France ", " deux semaines.", "pendant", "finished duration", "I traveled in France for two weeks.", ["depuis", "dans", "pour"], "Use 'pendant' for a completed block of time in the past."),
                ]),
        ]);

    public static readonly BlockDefinition Block8 = new(
        Id: "fr-b8",
        Title: "Real spoken French",
        Emoji: "🔥",
        Description: "Sound like a native with high-frequency idioms and everyday spoken expressions you hear in real conversations.",
        Lessons:
        [
            new("fr-b8-l1", "fr-b8", LessonKind.Words, "Essential spoken idioms",
                ["fr:ca_marche", "fr:ca_vaut_le_coup", "fr:avoir_du_mal_a", "fr:se_rendre_compte", "fr:laisser_tomber", "fr:nimporte_quoi", "fr:tant_pis", "fr:carrement"],
                ["fr:franchement", "fr:quand_meme"],
                [
                    new("fr-b8-l1-s1", ["fr:ca_marche", ",", "fr:carrement", "!"], "Sounds good, totally!"),
                    new("fr-b8-l1-s2", ["fr:franchement", ",", "fr:ca_vaut_le_coup", "!"], "Honestly, it's worth it!"),
                ],
                Tips:
                [
                    new(
                        "\"Ça marche !\" & \"Carrément !\"",
                        "In real spoken French, 'Ça marche !' is the universal 'Sounds good / Deal!', and 'Carrément !' means 'Totally / 100%!' — much livelier than textbook 'Oui, d'accord'.",
                        "On se voit à 19h ? — Ça marche, carrément !"),
                ]),

            new("fr-b8-l2", "fr-b8", LessonKind.Phrases, "Sounding like a native",
                ["fr:ca_marrange", "fr:ca_metonne", "fr:jai_hate_de", "fr:cest_dommage", "fr:pas_forcement", "fr:au_fait", "fr:un_truc", "fr:un_coup_de_main", "fr:jai_du_mal_a", "fr:je_me_suis_rendu_compte", "fr:te_revoir", "fr:que", "fr:cest_vrai", "fr:a_demain"],
                ["fr:ca_marche", "fr:ca_vaut_le_coup", "fr:tant_pis", "fr:carrement", "fr:comprendre", "fr:visiter", "fr:paris", "fr:franchement", "fr:demain", "fr:cest", "fr:genial"],
                [
                    new("fr-b8-l2-s1", ["fr:ca_marche", ",", "fr:ca_marrange", "fr:demain", "!"], "Sounds good, tomorrow works for me!"),
                    new("fr-b8-l2-s2", ["fr:jai_hate_de", "fr:te_revoir", "fr:bientot", "!"], "I can't wait to see you again soon!"),
                    new("fr-b8-l2-s3", ["fr:franchement", ",", "fr:ca_vaut_le_coup", "fr:quand_meme", "."], "Honestly, it's worth it anyway."),
                    new("fr-b8-l2-s4", ["fr:jai_du_mal_a", "fr:comprendre", "fr:tout", "."], "I have trouble understanding everything."),
                    new("fr-b8-l2-s5", ["fr:cest_dommage", ",", "fr:tant_pis", "."], "That's a shame, oh well."),
                    new("fr-b8-l2-s6", ["fr:pas_forcement", ",", "fr:ca_metonne", "fr:un_peu", "."], "Not necessarily, that surprises me a bit."),
                ],
                Tips:
                [
                    new(
                        "\"Se rendre compte que\" vs. \"se rendre compte de\"",
                        "Followed by a full clause, use 'que' ('Je me suis rendu compte que c'est vrai'). Followed by a noun, use 'de' ('Je me rends compte du problème').",
                        "Je me suis rendu compte que ça vaut le coup !"),
                ],
                FillBlanks:
                [
                    new("fr-b8-fb1", "Franchement, ça ", " vraiment le coup !", "vaut", "valoir · présent ('it's worth it')", "Honestly, it's really worth it!", ["va", "veut", "fait"], "'Ça vaut le coup' comes from valoir (to be worth)."),
                    new("fr-b8-fb2", "J'ai du mal ", " parler vite.", "à", "avoir du mal + preposition", "I have trouble speaking fast.", ["de", "pour", "en"], "Always 'avoir du mal à + infinitive'."),
                    new("fr-b8-fb3", "J'ai hâte ", " te revoir bientôt !", "de", "avoir hâte + preposition", "I can't wait to see you again soon!", ["à", "pour", "en"], "Always 'avoir hâte de + infinitive'."),
                    new("fr-b8-fb4", "Hier, je me suis ", " compte de mon erreur.", "rendu", "se rendre compte · passé composé", "Yesterday, I realized my mistake.", ["rendre", "rends", "rendais"], "Note: 'rendu' stays invariable in 'se rendre compte' (even for feminine speakers!)."),
                ]),

            new("fr-b8-l3", "fr-b8", LessonKind.Practice, "Natural spoken reactions",
                [],
                ["fr:ca_marche", "fr:ca_vaut_le_coup", "fr:tant_pis", "fr:carrement", "fr:ca_marrange", "fr:ca_metonne", "fr:jai_hate_de", "fr:cest_dommage", "fr:pas_forcement", "fr:au_fait", "fr:un_truc", "fr:un_coup_de_main", "fr:jai_du_mal_a", "fr:je_me_suis_rendu_compte", "fr:te_revoir", "fr:que", "fr:cest_vrai", "fr:a_demain", "fr:tu_pourrais", "fr:m_aider", "fr:tout_de_suite", "fr:cest", "fr:genial"],
                [
                    new("fr-b8-l3-s1", ["fr:au_fait", ",", "fr:ca_marrange", "fr:tres", "fr:bien", "."], "By the way, that suits me very well."),
                    new("fr-b8-l3-s2", ["fr:je_me_suis_rendu_compte", "fr:que", "fr:cest_vrai", "."], "I realized that it's true."),
                    new("fr-b8-l3-s3", ["fr:carrement", "!", "fr:ca_vaut_le_coup", "!"], "Totally! It's worth it!"),
                    new("fr-b8-l3-s4", ["fr:ca_marche", ",", "fr:a_demain", "!"], "Sounds good, see you tomorrow!"),
                ],
                FillBlanks:
                [
                    new("fr-b8-fb5", "Oh, laisse ", ", ce n'est pas grave !", "tomber", "laisser tomber ('forget it')", "Oh, drop it, it's no big deal!", ["tombé", "tombes", "tombe"], "'Laisse tomber !' = Forget it / Never mind!"),
                    new("fr-b8-fb6", "Tu peux me donner un ", " de main ?", "coup", "idiom ('a helping hand')", "Can you give me a hand?", ["main", "temps", "truc"], "'Donner un coup de main' = to lend a hand."),
                ],
                Dialogues:
                [
                    new("fr-b8-d1", "Léa", "👩🏽‍🎨", "Real-life French chat",
                    [
                        new("partner", null, new("fr-b8-d1-t1", ["fr:au_fait", ",", "fr:on_pourrait", "fr:prendre_un_verre", "fr:demain", "?"], "By the way, could we grab a drink tomorrow?")),
                        new("user", "Say totally! Tomorrow works for you.", new("fr-b8-d1-t2", ["fr:carrement", "!", "fr:ca_marrange", "fr:demain", "!"], "Totally! Tomorrow works for me!")),
                        new("partner", null, new("fr-b8-d1-t3", ["fr:genial", ",", "fr:jai_hate_de", "fr:te_revoir", "!"], "Awesome, I can't wait to see you again!")),
                        new("user", "Say sounds good, see you tomorrow!", new("fr-b8-d1-t4", ["fr:ca_marche", ",", "fr:a_demain", "!"], "Sounds good, see you tomorrow!")),
                    ]),
                ]),

            new("fr-b8-l4", "fr-b8", LessonKind.Review, "Fluency mastery review",
                [],
                ["fr:ca_marche", "fr:ca_vaut_le_coup", "fr:avoir_du_mal_a", "fr:se_rendre_compte", "fr:laisser_tomber", "fr:nimporte_quoi", "fr:tant_pis", "fr:carrement", "fr:ca_marrange", "fr:ca_metonne", "fr:jai_hate_de", "fr:cest_dommage", "fr:pas_forcement", "fr:au_fait", "fr:jai_du_mal_a", "fr:je_me_suis_rendu_compte", "fr:te_revoir", "fr:que", "fr:cest_vrai", "fr:a_demain"],
                [
                    new("fr-b8-l4-s1", ["fr:je_me_suis_rendu_compte", "fr:que", "fr:ca_vaut_le_coup", "."], "I realized that it's worth it."),
                    new("fr-b8-l4-s2", ["fr:jai_hate_de", "fr:te_revoir", ",", "fr:a_demain", "!"], "I can't wait to see you again, see you tomorrow!"),
                    new("fr-b8-l4-s3", ["fr:cest_dommage", ",", "fr:mais", "fr:tant_pis", "."], "That's a shame, but oh well."),
                    new("fr-b8-l4-s4", ["fr:pas_forcement", ",", "fr:cest_vrai", "fr:quand_meme", "."], "Not necessarily, it's true anyway."),
                ],
                FillBlanks:
                [
                    new("fr-b8-fb7", "Tu dis ", " quoi !", "n'importe", "idiom ('nonsense')", "You're talking nonsense!", ["pas", "rien", "tout"], "'Dire n'importe quoi' = to talk nonsense."),
                    new("fr-b8-fb8", "Ça m'", " vraiment que tu puisses venir demain.", "arrange", "s'arranger / arranger ('suits me')", "It really works for me that you can come tomorrow.", ["étonne", "marche", "vaut"], "'Ça m'arrange' = that suits me / works well for me."),
                ]),
        ]);
}
