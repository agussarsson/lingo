namespace Lingo.Domain.Knowledge;

/// <summary>
/// Arcs 1-4 (Notes 1-35): Ground-up Probability, Classical Statistics, Generalization & Evaluation,
/// and Classical ML Models & How They Train.
/// Formulas use standard LaTeX rendered via KaTeX on the frontend.
/// </summary>
public static class MlConceptsArcs1To4
{
    public static readonly IReadOnlyList<MlConceptEntry> Notes =
    [
        // ==================== ARC 1: Core Probability & Distributions ====================
        new(1, "random-variables", "Core Probability", "Random Variables, PMF & PDF",
            [],
            "A random variable maps an uncertain outcome (like a coin flip or tomorrow's temperature) to a number. For discrete outcomes, a PMF gives the exact probability of each value; for continuous outcomes, a PDF gives density — only the area under an interval is a real probability.",
            @"P(a \le X \le b) = \int_a^b f(x)\,dx \qquad \sum_x P(X = x) = 1",
            "A PDF value f(x) can be greater than 1 (as long as the total area integrates to 1) — a classic pitfall when debugging Gaussian likelihoods."),

        new(2, "expectation-variance", "Core Probability", "Expectation & Variance",
            ["random-variables"],
            "Expectation E[X] is the long-run average — the probability-weighted balance point of a distribution. Variance measures how far values typically spread around that center, squaring deviations so positive and negative gaps don't cancel out.",
            @"\mathbb{E}[X] = \sum_x x\,p(x) \qquad \operatorname{Var}(X) = \mathbb{E}\!\left[(X - \mu)^2\right] = \mathbb{E}[X^2] - \mu^2",
            "Standard deviation σ = √Var(X) brings spread back into the original units of X, while variance is easier to add because Var(X + Y) = Var(X) + Var(Y) for independent variables."),

        new(3, "covariance-correlation", "Core Probability", "Covariance & Correlation",
            ["expectation-variance"],
            "Covariance asks whether two variables tend to rise and fall together. Because covariance depends on the units of X and Y, correlation divides by both standard deviations to put linear co-movement on a clean scale from −1 to +1.",
            @"\operatorname{Cov}(X, Y) = \mathbb{E}\!\left[(X - \mu_X)(Y - \mu_Y)\right] \qquad \rho_{XY} = \frac{\operatorname{Cov}(X, Y)}{\sigma_X \sigma_Y}",
            "Zero correlation only means no LINEAR relationship — a clean U-shape like Y = X² can have ρ = 0 even though Y depends completely on X."),

        new(4, "conditional-independence", "Core Probability", "Conditional Probability & Independence",
            ["random-variables"],
            "Conditional probability P(A | B) shrinks the universe to only the worlds where B already happened, then asks how often A occurs inside that slice. Two events are independent when knowing B gives you zero new information about A.",
            @"P(A \mid B) = \frac{P(A \cap B)}{P(B)} \qquad \text{Independent: } P(A \mid B) = P(A)",
            "Careful: P(A | B) and P(B | A) are almost never the same — confusing 'probability of a positive test given disease' with 'probability of disease given a positive test' is the base-rate fallacy."),

        new(5, "bayes-theorem", "Core Probability", "Bayes' Theorem: Updating Beliefs",
            ["conditional-independence"],
            "Bayes' theorem flips conditional probabilities cleanly: start with your prior belief P(H), multiply by how well hypothesis H explains the observed data P(D | H), and normalize so probabilities sum to 1.",
            @"P(H \mid D) = \frac{P(D \mid H)\,P(H)}{P(D)}",
            "When an event is very rare (low prior P(H)), even a 99%-accurate detector produces mostly false alarms — Bayes' rule keeps your intuition grounded."),

        new(6, "discrete-distributions", "Core Probability", "Bernoulli, Binomial & Poisson",
            ["expectation-variance"],
            "Bernoulli models one yes/no trial (probability p); Binomial counts total successes in n independent trials; Poisson counts how many rare independent events happen in a fixed window of time or space at average rate λ.",
            @"P(X = k) = \binom{n}{k} p^k (1 - p)^{n - k} \qquad P(N = k) = \frac{\lambda^k e^{-\lambda}}{k!}",
            "In ML, Bernoulli drives binary classification, Categorical generalizes it to multi-class softmax, and Poisson models count targets like clicks per hour or server requests."),

        new(7, "normal-distribution", "Core Probability", "The Normal (Gaussian) Distribution",
            ["expectation-variance"],
            "The bell curve is defined completely by just two numbers: its center μ and spread σ. Roughly 68% of values sit within ±1σ, 95% within ±2σ, and 99.7% within ±3σ.",
            @"f(x) = \frac{1}{\sigma\sqrt{2\pi}} \exp\!\left(-\frac{(x - \mu)^2}{2\sigma^2}\right)",
            "Gaussians show up everywhere because summing many small independent nudges naturally produces a bell curve — and mathematically, Gaussians stay Gaussian under linear projections and conditioning."),

        new(8, "lln-clt", "Core Probability", "Law of Large Numbers & Central Limit Theorem",
            ["normal-distribution", "expectation-variance"],
            "The Law of Large Numbers says the sample average X̄ converges to the true mean μ as n grows. The Central Limit Theorem goes further: no matter how skewed the original data is, the distribution of X̄ itself becomes Gaussian with spread shrinking like 1/√n.",
            @"\bar{X}_n \approx \mathcal{N}\!\left(\mu,\; \frac{\sigma^2}{n}\right) \qquad \text{for large } n",
            "Because error shrinks at 1/√n, cutting estimation noise in half requires 4× as much data — a core rule of thumb in A/B testing and benchmark evaluation."),

        new(9, "joint-marginal-conditional", "Core Probability", "Joint, Marginal & Conditional Distributions",
            ["conditional-independence"],
            "A joint distribution p(x, y) holds the full story of how X and Y co-occur. Marginalizing sums (or integrates) out one variable to recover p(x) alone, while conditioning slices p(x, y) at a fixed value of x.",
            @"p(x, y) = p(y \mid x)\,p(x) \qquad p(x) = \int p(x, y)\,dy",
            "Discriminative models (like logistic regression or classifiers) learn p(y | x) directly; generative models (like VAEs or diffusion) model p(x) or the full joint p(x, y)."),

        // ==================== ARC 2: Classical Statistics & Inference ====================
        new(10, "sampling-standard-error", "Classical Statistics", "Sampling Distribution & Standard Error",
            ["lln-clt"],
            "Standard deviation measures how spread out individual data points are. Standard Error (SE) measures how much your sample mean would wobble if you repeated the entire data-collection experiment from scratch.",
            @"\operatorname{SE}(\bar{X}) = \frac{s}{\sqrt{n}}",
            "Always check whether an error bar on a chart shows SD (data spread) or SE (uncertainty of the mean) — with n = 10,000, SE becomes tiny even when individual points vary wildly."),

        new(11, "confidence-intervals", "Classical Statistics", "Confidence Intervals: What 95% Means",
            ["sampling-standard-error"],
            "A 95% confidence interval is a recipe that, across many repeated samples, captures the true fixed parameter 95% of the time. It describes the reliability of the interval procedure, not a 95% probability that a single fixed parameter 'moves around'.",
            @"\bar{x} \pm z_{0.975}\,\frac{s}{\sqrt{n}} \qquad (z_{0.975} \approx 1.96)",
            "Prefer reporting confidence intervals over bare p-values: an interval tells you both whether an effect is distinguishable from zero AND how big (or tiny) it could realistically be."),

        new(12, "hypothesis-pvalues", "Classical Statistics", "Hypothesis Testing & p-Values",
            ["sampling-standard-error", "conditional-independence"],
            "Start by assuming 'no effect' (the null hypothesis H₀). The p-value asks: if H₀ were truly the case, how likely would it be to see a result at least this extreme purely by chance?",
            @"p = P\!\left(|T| \ge |t_{\text{obs}}| \;\middle|\; H_0\right)",
            "A small p-value is NOT the probability that H₀ is true — and with huge sample sizes, even a microscopic, useless 0.01% lift can produce p < 0.001."),

        new(13, "power-effect-size", "Classical Statistics", "Type I/II Errors, Power & Effect Size",
            ["hypothesis-pvalues"],
            "Type I error (α) is a false alarm: claiming an effect when none exists. Type II error (β) is missing a real effect; Statistical Power (1 − β) is your probability of actually detecting a real effect of a given size.",
            @"\text{Power} = 1 - \beta = P(\text{reject } H_0 \mid H_1 \text{ true})",
            "Always run a quick power calculation before launching an A/B test or model comparison — an underpowered experiment wastes time and makes any 'significant' hit likely to be an inflated fluke."),

        new(14, "multiple-testing-fdr", "Classical Statistics", "Multiple Testing & False Discovery Rate",
            ["hypothesis-pvalues"],
            "If you test 20 unrelated metrics at α = 0.05, you have a 64% chance of getting at least one false positive by pure luck. Instead of harsh Bonferroni division (α / m), Benjamini–Hochberg controls the False Discovery Rate (FDR): the expected share of false alarms among your flagged winners.",
            @"p_{(k)} \le \frac{k}{m}\,q \qquad (\text{sorted } p_{(1)} \le \dots \le p_{(m)})",
            "Essential whenever screening dozens of features, dashboard KPIs, or prompt variants — otherwise you end up chasing noise."),

        new(15, "mle", "Classical Statistics", "Maximum Likelihood Estimation (MLE)",
            ["joint-marginal-conditional"],
            "MLE picks the parameter values θ that make the data you actually observed as probable as possible. We maximize the sum of log-probabilities instead of the product so tiny numbers don't underflow and sums differentiate cleanly.",
            @"\hat{\theta}_{\text{MLE}} = \arg\max_{\theta} \sum_{i=1}^{n} \log p(x_i \mid \theta)",
            "Almost every standard ML loss is secretly MLE in disguise: minimizing MSE is Gaussian MLE, and minimizing cross-entropy is Bernoulli/Categorical MLE!"),

        new(16, "mle-vs-map", "Classical Statistics", "Bayesian Inference & MAP Estimation",
            ["bayes-theorem", "mle"],
            "MLE trusts the observed data alone, which can overfit wildly when n is small. Maximum A Posteriori (MAP) adds a prior belief p(θ) — pulling extreme parameter estimates back toward plausible values until enough data overrides the prior.",
            @"\hat{\theta}_{\text{MAP}} = \arg\max_{\theta} \left[\sum_{i=1}^{n} \log p(x_i \mid \theta) + \log p(\theta)\right]",
            "L2 weight decay is mathematically identical to MAP with a Gaussian prior on weights, and L1 regularization is MAP with a sharper Laplace prior."),

        new(17, "entropy-cross-entropy", "Classical Statistics", "Entropy & Cross-Entropy",
            ["expectation-variance"],
            "Entropy H(p) measures average surprise (or uncertainty) in a distribution — a fair coin has max entropy, a two-headed coin has zero. Cross-entropy H(p, q) measures how surprised you are when true outcomes follow p but your model predicts q.",
            @"H(p) = -\sum_x p(x)\log p(x) \qquad H(p, q) = -\sum_x p(x)\log q(x)",
            "Cross-entropy is the training loss behind almost every classifier and LLM: predicting low probability on the true class/token incurs a huge logarithmic penalty."),

        new(18, "kl-cross-entropy", "Classical Statistics", "KL Divergence: Distance Between Distributions",
            ["entropy-cross-entropy"],
            "KL divergence is simply Cross-Entropy minus True Entropy — the extra surprise (or wasted bits) caused by using approximation q instead of truth p. It is always ≥ 0, zero only when p = q, and notably asymmetric.",
            @"D_{\text{KL}}(p \,\|\, q) = \sum_x p(x)\log\frac{p(x)}{q(x)} = H(p, q) - H(p)",
            "Forward KL D_KL(p ‖ q) forces q to cover all modes of p (standard LLM pretraining), while reverse KL D_KL(q ‖ p) forces q to stay inside high-probability peaks (VAEs & RLHF)."),

        // ==================== ARC 3: Generalization & Evaluation ====================
        new(19, "splits-leakage", "Generalization & Evaluation", "Train / Val / Test Splits & Data Leakage",
            ["sampling-standard-error"],
            "Train fits parameters, Validation tunes hyperparameters and picks models, and Test stays untouched until the very end for an honest generalization estimate. Data leakage happens whenever information from validation/test sneaks into training — like fitting scalers or imputers before splitting.",
            @"\text{Fit preprocessing on } \mathcal{D}_{\text{train}} \;\longrightarrow\; \text{Transform } \mathcal{D}_{\text{val}},\,\mathcal{D}_{\text{test}}",
            "For time series or user-grouped data, random splits leak future or same-user patterns — always split chronologically or by group ID."),

        new(20, "overfitting-capacity", "Generalization & Evaluation", "Overfitting, Underfitting & Capacity",
            ["splits-leakage"],
            "An underfitting model is too rigid to capture the real pattern, so both training and validation errors stay high. An overfitting model memorizes quirks and noise in the training set — training error plunges while validation error climbs.",
            @"\text{Generalization Gap} = \mathcal{L}_{\text{test}}(\hat{f}) - \mathcal{L}_{\text{train}}(\hat{f})",
            "Look at learning curves (train vs. val loss over data size or epochs): a tiny gap with high loss means you need more capacity or better features; a wide gap means you need more data or regularization."),

        new(21, "bias-variance", "Generalization & Evaluation", "Bias–Variance Decomposition",
            ["expectation-variance", "overfitting-capacity"],
            "Expected squared test error splits cleanly into three parts: irreducible noise σ² in the world, squared Bias (systematic error from simplifying assumptions), and Variance (how wildly predictions change if you retrain on a fresh sample).",
            @"\mathbb{E}\!\left[(y - \hat{f}(x))^2\right] = \sigma^2 + \operatorname{Bias}(\hat{f})^2 + \operatorname{Var}(\hat{f})",
            "This single equation explains the main ensemble strategies: Random Forests average deep trees to slash Variance, while Gradient Boosting chains shallow trees to slash Bias."),

        new(22, "cv-bootstrap", "Generalization & Evaluation", "Cross-Validation & Bootstrap Resampling",
            ["splits-leakage", "sampling-standard-error"],
            "k-Fold Cross-Validation splits data into k slices so every example serves as validation once, giving a much steadier estimate than a single split. Bootstrap resamples your dataset with replacement B times to estimate confidence intervals for any metric — even F1 or AUROC.",
            @"\text{CV}_k = \frac{1}{k}\sum_{j=1}^{k} \mathcal{L}\!\left(\hat{f}^{(-j)},\, \mathcal{D}_j\right)",
            "On imbalanced classification datasets, always use Stratified k-Fold so every fold keeps the same rare-class ratio."),

        new(23, "precision-recall-f1", "Generalization & Evaluation", "Precision, Recall & F1 Score",
            ["conditional-independence"],
            "When positives are rare (like 1% fraud), 99% accuracy is trivial and meaningless. Precision asks 'of the alarms I raised, how many were real?'; Recall asks 'of all real cases, how many did I catch?'; F1 is their harmonic mean.",
            @"\text{Precision} = \frac{TP}{TP + FP} \qquad \text{Recall} = \frac{TP}{TP + FN} \qquad F_1 = \frac{2PR}{P + R}",
            "Because F1 uses the harmonic mean, a model with 100% precision and 2% recall gets a dismal F1 ≈ 0.04 — it rewards balance, though in production you should tune the threshold to real FP vs. FN costs."),

        new(24, "roc-auroc", "Generalization & Evaluation", "ROC Curves & AUROC",
            ["precision-recall-f1"],
            "An ROC curve sweeps the decision threshold from 1 down to 0, plotting True Positive Rate against False Positive Rate. AUROC has a crisp probabilistic meaning: the chance your model scores a random positive higher than a random negative.",
            @"\text{AUROC} = P\!\left(\hat{s}(x^+) > \hat{s}(x^-)\right)",
            "AUROC measures pure ranking quality across all thresholds — on heavily imbalanced problems, also inspect PR-AUC because ROC can look overly optimistic when negatives vastly outnumber positives."),

        new(25, "calibration-scoring", "Generalization & Evaluation", "Calibration, Brier Score & Temperature Scaling",
            ["entropy-cross-entropy", "roc-auroc"],
            "A model is calibrated when predictions of 0.80 actually happen 80% of the time. High AUROC does NOT guarantee calibration — neural nets are often overconfident. Dividing logits by a single scalar temperature T fitted on validation fixes probabilities without touching accuracy.",
            @"\text{Brier} = \frac{1}{N}\sum_{i=1}^{N} (\hat{p}_i - y_i)^2 \qquad \hat{p} = \operatorname{softmax}\!\left(\frac{z}{T}\right)",
            "Calibration matters any time downstream decisions multiply probability by cost or reward — like medical triage, bidding, or abstaining when an LLM is unsure."),

        new(26, "conformal-prediction", "Generalization & Evaluation", "Conformal Prediction: Guaranteed Intervals",
            ["confidence-intervals", "calibration-scoring"],
            "Conformal prediction wraps ANY black-box model and outputs a prediction set or interval with a finite-sample coverage guarantee (e.g. ≥ 90% right) — without assuming Gaussian errors or a correct model, only that calibration and test points are exchangeable.",
            @"\hat{q} = \text{Quantile}_{\frac{\lceil(n+1)(1-\alpha)\rceil}{n}}(s_1, \dots, s_n) \implies P(Y \in C(X)) \ge 1 - \alpha",
            "Split-conformal takes ~10 lines of code on a held-out calibration set and automatically widens uncertainty sets on ambiguous inputs."),

        // ==================== ARC 4: Classical Models & How They Train ====================
        new(27, "linear-regression-ols", "Classical Models", "Linear Regression & Least Squares",
            ["mle", "bias-variance"],
            "Linear regression predicts a continuous target as a weighted sum of features. Training minimizes the sum of squared residuals — a convex bowl with a unique global minimum that can be solved either in closed form (Normal Equations / QR) or via gradient descent.",
            @"\hat{y} = w^\top x + b \qquad \hat{w} = (X^\top X)^{-1} X^\top y",
            "In practice, libraries solve it via SVD or QR decomposition rather than explicitly inverting XᵀX, which avoids numerical blow-ups when features are correlated."),

        new(28, "reg-as-priors", "Classical Models", "L2 (Ridge) & L1 (Lasso) Regularization",
            ["linear-regression-ols", "mle-vs-map"],
            "Adding a weight penalty keeps coefficients from exploding on noisy or correlated features. L2 (Ridge) shrinks all weights smoothly toward zero; L1 (Lasso) has sharp diamond corners that drive weak feature weights to exact zero — giving automatic feature selection.",
            @"\min_{w}\; \|Xw - y\|_2^2 + \lambda\|w\|_2^2 \qquad \text{vs.} \qquad \min_{w}\; \|Xw - y\|_2^2 + \lambda\|w\|_1",
            "Always standardize features (zero mean, unit variance) before applying L1/L2 penalties so features with larger raw units aren't unfairly under-penalized."),

        new(29, "logistic-regression", "Classical Models", "Logistic Regression & Log-Loss",
            ["linear-regression-ols", "entropy-cross-entropy"],
            "To predict a probability between 0 and 1, logistic regression passes a linear score through the sigmoid function. Unlike linear regression, there is no closed-form weight formula — it trains iteratively (via gradient descent or L-BFGS) to minimize convex binary cross-entropy.",
            @"\hat{p} = \sigma(w^\top x + b) = \frac{1}{1 + e^{-(w^\top x + b)}}",
            "Despite its simplicity, regularized logistic regression is a fast, well-calibrated, interpretable baseline that often beats heavier models on clean tabular or sparse text features."),

        new(30, "decision-trees", "Classical Models", "Decision Trees: Greedy Impurity Splits",
            ["entropy-cross-entropy"],
            "A decision tree carves feature space into axis-aligned boxes using yes/no questions. At each node, training greedily scans features and thresholds to pick the split that drops class impurity (Gini or Entropy) — or squared error for regression — the most.",
            @"\text{Gini}(S) = 1 - \sum_{c} p_c^2 \qquad \Delta I = I(S) - \frac{|S_L|}{|S|}I(S_L) - \frac{|S_R|}{|S|}I(S_R)",
            "Trees handle non-linear interactions and mixed scales effortlessly with zero feature scaling — but a single deep tree has very high variance and overfits easily unless pruned or ensembled."),

        new(31, "random-forests", "Classical Models", "Bagging & Random Forests",
            ["decision-trees", "bias-variance", "cv-bootstrap"],
            "Random Forests train hundreds of deep, low-bias trees in parallel, each on a different bootstrap sample AND only allowing a random subset of features at every split. De-correlating the trees lets averaging dramatically shrink variance without raising bias.",
            @"\hat{f}_{\text{RF}}(x) = \frac{1}{B}\sum_{b=1}^{B} T_b(x)",
            "Hard to break, embarrassingly parallel, and gives free 'out-of-bag' validation estimates from the ~37% of rows left out of each tree's bootstrap draw."),

        new(32, "gradient-boosting", "Classical Models", "Gradient Boosting (XGBoost / LightGBM)",
            ["decision-trees", "bias-variance"],
            "Instead of averaging independent deep trees, Gradient Boosting trains shallow trees SEQUENTIALLY: each new tree is fitted to the negative gradient (residuals) of the loss left behind by all previous trees, step by step nudging predictions closer to the truth.",
            @"\hat{f}_m(x) = \hat{f}_{m-1}(x) + \eta\, h_m(x), \qquad h_m \approx -\nabla_{\hat{f}} \mathcal{L}(y, \hat{f}_{m-1})",
            "Still the undisputed king of structured tabular data! Shrinkage (learning rate η), shallow depth, and column subsampling keep boosting from overfitting."),

        new(33, "knn-distance", "Classical Models", "k-Nearest Neighbors & the Curse of Dimensionality",
            ["overfitting-capacity"],
            "k-NN is a 'lazy' learner: it does almost zero work during training and simply looks up the k closest training points at prediction time. Small k gives jagged, high-variance boundaries; large k smooths everything out toward higher bias.",
            @"\hat{y}(x) = \frac{1}{k}\sum_{i \in \mathcal{N}_k(x)} y_i",
            "In high dimensions, almost all points become nearly equidistant (the curse of dimensionality) — which is why k-NN shines only on low-dimensional features or learned dense embeddings (vector search)."),

        new(34, "svm-margin", "Classical Models", "Support Vector Machines & the Margin",
            ["logistic-regression", "reg-as-priors"],
            "Many lines can separate two classes, so an SVM picks the hyperplane that maximizes the empty 'street width' (margin) to the nearest points — the support vectors. Using the kernel trick, SVMs compute dot products in high-dimensional spaces without ever forming those coordinates explicitly.",
            @"\min_{w, b}\; \frac{1}{2}\|w\|_2^2 + C\sum_{i=1}^{n}\max\!\left(0,\, 1 - y_i(w^\top x_i + b)\right)",
            "Notice how clean the hinge loss is: points safely outside the margin contribute zero gradient, so the boundary depends solely on the hardest boundary examples."),

        new(35, "kmeans-pca", "Classical Models", "k-Means & PCA: Unsupervised Structure",
            ["covariance-correlation", "linear-regression-ols"],
            "Without labels, k-Means alternates two tiny steps: assign each point to its nearest centroid, then move each centroid to the mean of its cluster. PCA finds orthogonal directions (eigenvectors of the covariance matrix) that capture the maximum variance in fewer dimensions.",
            @"\text{PCA: } \max_{\|v\|_2 = 1}\; v^\top \Sigma v \qquad (\Sigma v = \lambda v)",
            "PCA is great for compression, visualization, and denoising — just remember to center (and usually scale) features first, and note that PCA only finds linear subspaces."),
    ];
}
