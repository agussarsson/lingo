namespace Lingo.Domain.Knowledge;

/// <summary>
/// Sequenced MSc-level AI & Statistics refresher notes organized into 5 cohesive arcs.
/// Designed for low-pressure reading (no tests, no locks) where later notes tie back to earlier foundations.
/// </summary>
public static class MlConceptsCatalog
{
    public static readonly IReadOnlyList<MlConceptEntry> All =
    [
        // ==================== ARC 1: Probability & Inference ====================
        new(1, "mle-vs-map", "Probability & Inference", "MLE vs. MAP Estimation",
            [],
            "Maximum Likelihood Estimation picks parameters θ that make the observed data most probable, treating θ as an unknown constant. Maximum A Posteriori adds a prior p(θ), trading a little bias for lower variance when data is scarce or high-dimensional. Crucially, MAP is still a point estimate — it ignores posterior width and parameter uncertainty.",
            "θ_MLE = argmax Σ log p(x_i | θ)   ·   θ_MAP = argmax [ Σ log p(x_i | θ) + log p(θ) ]",
            "Every L2-regularized loss is MAP under a Gaussian prior; L1 is MAP under a Laplace prior. Whenever data volume grows large, the likelihood sum dominates the fixed prior unless model capacity grows with N."),

        new(2, "exp-families", "Probability & Inference", "Exponential Families & Sufficient Statistics",
            ["mle-vs-map"],
            "Gaussian, Bernoulli, Poisson, Categorical, Gamma, and Dirichlet all belong to one unified family. By the Pitman–Koopman–Darmois theorem, exponential families are essentially the only distributions with fixed-size sufficient statistics T(x) that summarize an arbitrary sample size without losing any information about θ.",
            "p(x | η) = h(x) exp( ηᵀ T(x) − A(η) ),   where ∇A(η) = E[T(x)] and ∇²A(η) = Cov(T(x))",
            "The log-partition function A(η) is always convex, which guarantees that canonical GLMs (logistic, softmax, Poisson regression) have convex negative log-likelihoods with no spurious local minima."),

        new(3, "kl-cross-entropy", "Probability & Inference", "KL Divergence & Cross-Entropy",
            ["mle-vs-map"],
            "Cross-entropy H(p, q) measures the average bits needed to encode samples from true distribution p using a code optimal for q. Subtracting p's irreducible entropy H(p) leaves the KL divergence D_KL(p ‖ q) — the excess coding cost. Because KL is asymmetric, forward KL D_KL(p ‖ q) is mode-covering (mean-seeking), while reverse KL D_KL(q ‖ p) is mode-seeking.",
            "H(p, q) = H(p) + D_KL(p ‖ q)   ·   D_KL(p ‖ q) = E_{x~p}[ log(p(x) / q(x)) ] ≥ 0",
            "Training an LLM with next-token cross-entropy minimizes forward KL from the empirical data distribution, encouraging the model to cover all plausible continuations. Variational inference and RLHF penalties typically use reverse KL to keep the policy tightly concentrated on high-probability modes."),

        new(4, "fisher-cramer-rao", "Probability & Inference", "Fisher Information & the Cramér–Rao Bound",
            ["mle-vs-map", "kl-cross-entropy"],
            "Fisher Information I(θ) measures how sharply the log-likelihood curves around θ — equivalently, it is the local Hessian of KL divergence between p_θ and p_{θ+δ}. High curvature means data tightly pins down θ; flat curvature means many θ values explain the data equally well. The Cramér–Rao bound says no unbiased estimator can achieve variance below I(θ)⁻¹.",
            "I(θ) = E[ ∇log p(x|θ) ∇log p(x|θ)ᵀ ] = −E[ ∇²log p(x|θ) ]   ·   Var(θ̂) ≥ I(θ)⁻¹",
            "Natural Gradient Descent preconditions steps by I(θ)⁻¹ so parameter updates move a fixed distance in distribution space (KL) rather than arbitrary Euclidean weight space — the foundation behind K-FAC and TRPO."),

        new(5, "concentration-hoeffding", "Probability & Inference", "Concentration Inequalities & Hoeffding's Bound",
            ["mle-vs-map"],
            "While the Central Limit Theorem describes asymptotic behavior as n → ∞, concentration inequalities give exact, non-asymptotic finite-sample guarantees on how far an empirical average can deviate from its expectation. Hoeffding's inequality shows that for bounded i.i.d. variables, tail probability decays exponentially in nε².",
            "P( |X̄_n − μ| ≥ ε ) ≤ 2 exp( −2 n ε² / (b − a)² )",
            "Hoeffding + union bound immediately yield classical PAC generalization bounds and UCB bandit exploration bonuses (√(2 log t / n_a)). Tighter Bernstein bounds incorporate variance when variance is much smaller than the range."),

        new(6, "calibration-scoring", "Probability & Inference", "Calibration, Brier Score & Proper Scoring Rules",
            ["kl-cross-entropy"],
            "A model is calibrated if events predicted with probability 0.8 actually occur 80% of the time. Accuracy and AUROC ignore calibration completely — a model can have 0.95 AUROC while being wildly overconfident. Proper scoring rules (log loss, Brier score) are uniquely minimized by the true conditional probability, rewarding both sharpness and calibration.",
            "Brier = (1/N) Σ (p̂_i − y_i)²   ·   ECE = Σ_m (|B_m|/N) |acc(B_m) − conf(B_m)|",
            "Modern neural networks and RLHF-tuned LLMs are notoriously overconfident. Temperature scaling (dividing logits by a single scalar T fitted on a held-out validation set) fixes calibration without changing argmax accuracy."),

        new(7, "empirical-bayes", "Probability & Inference", "Empirical Bayes & James–Stein Shrinkage",
            ["mle-vs-map"],
            "In 1961 Stein proved a shocking result: when estimating ≥ 3 independent Gaussian means simultaneously, the sample mean is inadmissible — shrinking every estimate slightly toward a shared grand mean strictly lowers total squared error, even for unrelated quantities! Empirical Bayes interprets this cleanly: estimate the prior hyperparameters from the pooled data itself.",
            "θ̂_JS = μ_0 + (1 − (d − 2)σ² / ‖x − μ_0‖²)_+ (x − μ_0)",
            "Hierarchical shrinkage powers A/B test variance reduction, CTR estimation for rare ad/item IDs, and sports/recommender ratings where cold-start entities borrow statistical strength from the population."),

        // ==================== ARC 2: Statistical Learning & Causality ====================
        new(8, "bias-variance", "Statistical Learning & Causality", "Bias–Variance Decomposition",
            ["mle-vs-map"],
            "Under squared error, expected test error decomposes cleanly into three orthogonal terms: irreducible noise σ², squared bias (systematic error of the model class), and variance (sensitivity to which training set you happened to draw). Classical theory predicts a U-shaped test curve as complexity increases.",
            "E[(y − f̂(x))²] = σ² + (E[f̂(x)] − f(x))² + Var(f̂(x))",
            "Bagging (Random Forests) attacks variance via averaging low-bias trees; boosting attacks bias sequentially. Understanding this split also sets up why modern overparameterized networks exhibit Double Descent later."),

        new(9, "reg-as-priors", "Statistical Learning & Causality", "Regularization Geometry: L2 vs. L1 vs. Early Stopping",
            ["mle-vs-map", "bias-variance"],
            "Adding a penalty λ‖w‖_p^p constrains parameters to an L_p ball. Because the L1 diamond has sharp corners on the coordinate axes, level curves of the loss tend to hit a corner first, yielding exact zeros (sparsity). L2 shrinks smoothly across correlated features, and gradient descent with early stopping acts as an implicit spectral filter suppressing low-singular-value noise directions.",
            "min_w L(w) + λ‖w‖₁ (sparse)   vs.   min_w L(w) + λ‖w‖₂² (ridge shrinkage)",
            "In linear models with Gaussian noise, early-stopped GD closely tracks Ridge regularization with effective λ ≈ 1 / (η · t). In deep nets, weight decay and data augmentation control effective capacity far better than raw parameter count."),

        new(10, "bootstrap-permutation", "Statistical Learning & Causality", "Bootstrap & Permutation Tests",
            ["concentration-hoeffding"],
            "When analytical sampling distributions are ugly or unknown (medians, F1 scores, AUROC differences, tree ensembles), resampling replaces algebra with compute. The nonparametric bootstrap resamples with replacement to estimate uncertainty/CIs, while permutation tests shuffle group labels to sample the exact null distribution without distributional assumptions.",
            "Bootstrap SE: std( θ̂*(1), …, θ̂*(B) )   where each sample draws n points with replacement",
            "Watch out for correlated data (time series, clustered users): naive i.i.d. bootstrap underestimates variance — use block bootstrap or cluster bootstrap by user_id instead."),

        new(11, "multiple-testing-fdr", "Statistical Learning & Causality", "Multiple Testing & Benjamini–Hochberg FDR",
            ["bootstrap-permutation"],
            "Running 20 independent hypothesis tests at α = 0.05 gives a 64% chance of at least one false positive! Bonferroni (α/m) controls Family-Wise Error Rate but crushes statistical power when testing thousands of features or experiments. Benjamini–Hochberg controls the False Discovery Rate — the expected fraction of rejected nulls that are false.",
            "Sort p_(1) ≤ … ≤ p_(m); reject up to largest k with p_(k) ≤ (k / m) · q",
            "Essential whenever screening hundreds of A/B metrics, feature importance scores, or genomics markers. Always separate exploratory discovery from pre-registered confirmatory tests."),

        new(12, "conformal-prediction", "Statistical Learning & Causality", "Conformal Prediction: Distribution-Free Uncertainty",
            ["calibration-scoring", "concentration-hoeffding"],
            "Conformal prediction wraps ANY black-box model (XGBoost, ResNet, LLM) and turns point predictions into prediction sets C(x) with an exact finite-sample coverage guarantee — assuming only exchangeability of calibration and test points, with zero distributional or model-correctness assumptions!",
            "Compute nonconformity scores s_i on n cal points; q̂ = Quantile_{⌈(n+1)(1−α)⌉/n}(s);  P(Y_test ∈ C(X_test)) ≥ 1 − α",
            "Incredibly practical in production: split-conformal takes ~10 lines of code, costs almost zero compute, and outputs wider intervals automatically on hard/ambiguous inputs. Beware covariate shift, which breaks exchangeability unless weighted."),

        new(13, "causal-dags-backdoor", "Statistical Learning & Causality", "Causal DAGs, d-Separation & the Backdoor Criterion",
            ["bias-variance"],
            "Predictive correlation P(Y|X) differs fundamentally from interventional effect P(Y|do(X)). In a causal DAG, controlling for a confounder (X ← Z → Y) removes spurious bias, whereas controlling for a collider (X → Z ← Y) CREATES spurious correlation (Berkson's paradox) and controlling for a mediator blocks the effect you want to measure!",
            "Backdoor adjustment: P(Y | do(X=x)) = Σ_z P(Y | X=x, Z=z) P(Z=z)",
            "Never blindly throw every available feature into a causal regression — 'kitchen-sink' adjustment often opens collider paths or introduces post-treatment bias. Draw the DAG first."),

        new(14, "iv-simpson", "Statistical Learning & Causality", "Simpson's Paradox & Instrumental Variables",
            ["causal-dags-backdoor"],
            "Simpson's paradox occurs when a trend reverses after aggregating or stratifying by a third variable — the data alone cannot tell you whether the aggregate or stratified view is right; only the causal graph can! When unobserved confounders U distort X → Y, an Instrumental Variable Z that affects X cleanly without directly affecting Y isolates the local causal effect.",
            "Wald IV estimator: β_IV = Cov(Y, Z) / Cov(X, Z)   (requires relevance + exclusion + independence)",
            "Classic ML/tech use case: randomized encouragement designs (A/B testing a notification nudging users to try a feature) use assignment Z as an instrument for actual feature adoption X."),

        // ==================== ARC 3: Optimization & Generalization ====================
        new(15, "sgd-flat-minima", "Optimization & Generalization", "SGD Noise & Flat Minima",
            ["reg-as-priors"],
            "Mini-batch SGD is not merely a noisy approximation of full-batch gradient descent — the anisotropic gradient noise scales inversely with batch size (∝ η/B) and preferentially escapes sharp, narrow valleys where test-loss shift hurts most, settling into flatter basins with smaller Hessian eigenvalues.",
            "Noise covariance Σ_SGD ≈ (η / B) · Cov(∇ℓ_i(w))",
            "When scaling batch size up linearly, you typically scale learning rate up (with warmup) to preserve the η/B noise-temperature ratio — though past the 'critical batch size', further batching yields diminishing returns."),

        new(16, "adam-vs-adamw", "Optimization & Generalization", "Adam vs. AdamW & Decoupled Weight Decay",
            ["sgd-flat-minima", "reg-as-priors"],
            "In plain SGD, L2 regularization and weight decay are mathematically identical. In adaptive optimizers like Adam, adding λ‖w‖² to the loss pushes λw into both the first moment m_t and the second-moment denominator √v_t — inadvertently shrinking regularization on parameters with large historical gradients! AdamW decouples weight decay directly from the adaptive step.",
            "AdamW: w_{t+1} = (1 − ηλ) w_t − η · m̂_t / (√v̂_t + ε)",
            "AdamW is the universal default for training Transformers and Vision models. Remember that weight decay should typically be excluded from LayerNorm/RMSNorm gains and bias terms."),

        new(17, "implicit-reg", "Optimization & Generalization", "Implicit Regularization & Benign Overfitting",
            ["bias-variance", "sgd-flat-minima"],
            "Overparameterized models have infinitely many weight vectors that achieve zero training loss — so why don't they all fail catastrophically? Gradient descent itself introduces an implicit inductive bias: on separable logistic regression it converges in direction to the max-margin (L2 SVM) solution, and in linear regression it finds the minimum-norm interpolator.",
            "lim_{t→∞} w(t) / ‖w(t)‖₂ = w_max-margin   (Soudry et al., 2018)",
            "Generalization in deep learning is governed far more by optimization dynamics, data geometry, and inductive bias than by classical VC dimension or raw parameter counts."),

        new(18, "double-descent", "Optimization & Generalization", "The Double Descent Phenomenon",
            ["bias-variance", "implicit-reg"],
            "Classical bias–variance theory stops at the interpolation threshold where model capacity N_params ≈ N_data. Right at that threshold, only a razor-thin, wildly oscillating function can fit noisy labels, causing test error to spike. Push capacity well PAST interpolation, and minimum-norm inductive bias lets the model absorb label noise in harmless high-frequency directions while recovering a smooth signal — so test error drops a second time!",
            "Underparameterized (U-curve) → Interpolation peak (N_p ≈ N) → Modern overparameterized descent",
            "Double descent appears across model size, training epochs, and even dataset size. Strong ridge/weight-decay tuning can smooth out or eliminate the interpolation peak."),

        new(19, "grokking", "Optimization & Generalization", "Grokking & Representation Phase Transitions",
            ["implicit-reg", "double-descent"],
            "In algorithmic tasks like modular addition, a Transformer can reach 100% training accuracy while sitting at chance test accuracy for thousands of steps — then abruptly 'grok' and jump to ~100% test accuracy! Under weight decay, the memorizing circuit is higher-norm than the true generalizing Fourier circuit, so regularization slowly erodes memorization until the cleaner representation wins.",
            "Phase 1: Fast memorization (high ‖w‖) → Phase 2: Weight-decay cleanup → Phase 3: Sudden generalizing circuit",
            "Grokking is a vivid reminder that training loss plateauing near zero does not always mean internal representations have finished reorganizing."),

        new(20, "reparam-gumbel", "Optimization & Generalization", "Reparameterization Trick & Gumbel-Softmax",
            ["kl-cross-entropy"],
            "Backpropagating through a stochastic node z ~ q_φ(z|x) fails directly because sampling isn't differentiable in φ (leaving high-variance REINFORCE/score-function estimators). The reparameterization trick isolates randomness into a parameter-free noise variable ε, making z = g_φ(ε, x) deterministic and low-variance differentiable. For discrete categories, Gumbel-Softmax relaxes argmax via temperature τ.",
            "z = μ_φ(x) + σ_φ(x) ⊙ ε,  ε ~ N(0, I)   ·   y_i = softmax((log π_i + g_i) / τ)",
            "Core building block of VAEs, latent diffusion, differentiable routing/architecture search, and discrete latent variable models (often combined with the Straight-Through Estimator during the forward pass)."),

        new(21, "vi-elbo", "Optimization & Generalization", "Variational Inference & the ELBO",
            ["kl-cross-entropy", "reparam-gumbel"],
            "Exact posterior inference p(z|x) = p(x, z)/p(x) is usually intractable because integrating p(x) = ∫p(x, z)dz over high-dimensional z blows up. Variational Inference replaces integration with optimization: pick a tractable family q_φ(z|x) and maximize the Evidence Lower Bound (ELBO), which simultaneously maximizes data reconstruction and minimizes reverse KL to the prior.",
            "log p(x) = ELBO(φ) + D_KL(q_φ(z|x) ‖ p(z|x))   ·   ELBO = E_q[log p(x|z)] − D_KL(q_φ(z|x) ‖ p(z))",
            "The ELBO unifies VAEs, Diffusion training objectives, and EM (where the E-step sets q = p(z|x) exactly). Because VI optimizes reverse KL, posterior approximations tend to underestimate variance."),

        // ==================== ARC 4: Transformers & Modern Architectures ====================
        new(22, "scaled-attention", "Transformers & Modern Architectures", "Scaled Dot-Product Attention & Gradient Stability",
            ["exp-families"],
            "If queries q and keys k have i.i.d. zero-mean unit-variance entries, their dot product qᵀk has variance d_k. Without dividing by √d_k, large d_k pushes logits into extreme tails where softmax saturates into near-one-hot vectors with vanishing gradients. Scaling restores unit variance so attention stays trainable at high dimension.",
            "Attention(Q, K, V) = softmax( (Q Kᵀ) / √d_k ) V",
            "Multi-Head Attention splits the residual stream into h parallel low-rank subspaces so different heads can simultaneously track syntax, coreference, induction patterns, and long-range retrieval."),

        new(23, "rope", "Transformers & Modern Architectures", "Rotary Positional Embeddings (RoPE)",
            ["scaled-attention"],
            "Self-attention is permutation-equivariant by itself and needs positional information. Rather than adding absolute position vectors to token embeddings, RoPE rotates pairs of Q and K dimensions by an angle proportional to token position m. Because R_mᵀ R_n = R_{n−m}, the dot product depends purely on RELATIVE distance (n − m) while keeping fast linear-time projection!",
            "(R_m q)ᵀ (R_n k) = qᵀ R_{n−m} k",
            "RoPE powers Llama, Qwen, Mistral, and Gemma — and enables long-context extension tricks (YaRN / NTK-aware scaling) by stretching rotation frequencies rather than retraining from scratch."),

        new(24, "kv-cache-decoding", "Transformers & Modern Architectures", "KV-Cache & Memory-Bound Autoregressive Decoding",
            ["scaled-attention"],
            "Autoregressive generation has two completely different hardware regimes. Prefill processes the entire prompt in parallel (compute-bound, high GPU FLOP utilization). Decoding generates one token at a time while caching past K and V tensors — each step reads all model weights plus the entire KV cache from HBM just to do a tiny matrix-vector multiply, making decoding heavily memory-bandwidth-bound!",
            "KV cache bytes ≈ 2 · n_layers · n_kv_heads · d_head · seq_len · batch · bytes_per_param",
            "Grouped-Query Attention (GQA), Multi-Query Attention (MQA), and DeepSeek's Multi-Head Latent Attention (MLA) exist specifically to shrink the KV cache so GPUs can serve far larger batches and longer contexts."),

        new(25, "flash-attention", "Transformers & Modern Architectures", "FlashAttention & IO-Aware Tiling",
            ["scaled-attention", "kv-cache-decoding"],
            "Standard attention materializes the N × N attention matrix in slow GPU HBM, making memory I/O — not FLOPs — the real bottleneck at long sequence lengths. FlashAttention computes the EXACT same attention output by tiling Q, K, V into fast on-chip SRAM and maintaining running softmax normalization statistics (online softmax), never writing the N × N matrix to HBM!",
            "Memory: O(N²) → O(N)   ·   Exact output via online rescaling of (m_block, l_block)",
            "A masterclass in hardware-aware ML: FlashAttention actually does slightly MORE FLOPs during the backward pass (recomputing attention instead of storing it) yet runs 2–4× faster end-to-end because HBM traffic drops dramatically."),

        new(26, "moe-routing", "Transformers & Modern Architectures", "Mixture of Experts (MoE) & Load Balancing",
            ["scaled-attention"],
            "Dense Transformers activate every parameter on every token, coupling model knowledge capacity tightly to inference FLOPs. Sparse MoE replaces the FFN block with E parallel expert FFNs and a lightweight router selecting the top-k (often k = 2) experts per token. This decouples total parameters from active FLOPs — at the cost of higher memory footprint and router collapse risk.",
            "y = Σ_{i ∈ TopK(g(x))} softmax(g(x))_i · E_i(x)   +   L_aux (load-balancing loss)",
            "Without auxiliary load-balancing (or bias-based auxiliary-free balancing), the router collapses onto 1–2 experts early in training. MoE shines when you have enough VRAM/cluster memory to hold total weights while paying only active-parameter compute."),

        new(27, "lora", "Transformers & Modern Architectures", "LoRA & Intrinsic Low-Rank Adaptation",
            ["reg-as-priors", "scaled-attention"],
            "Fine-tuning a 70B model updates billions of weights, yet empirical studies show that task-specific weight deltas ΔW have remarkably low intrinsic rank. LoRA freezes the pretrained weight W₀ and injects a trainable bottleneck ΔW = B A with rank r ≪ d (initializing B = 0 so training starts cleanly at W₀). After training, B A merges back into W₀ with zero inference latency overhead!",
            "h = W₀ x + (α / r) B A x,   where A ∈ R^{r × d_in}, B ∈ R^{d_out × r}",
            "LoRA cuts optimizer-state memory by orders of magnitude (especially paired with 4-bit base weights in QLoRA) and lets one base model serve dozens of lightweight tenant adapters simultaneously."),

        new(28, "diffusion-score", "Transformers & Modern Architectures", "Diffusion Models & Score Matching",
            ["vi-elbo", "reparam-gumbel"],
            "Diffusion models gradually corrupt data x₀ into pure Gaussian noise via a forward SDE, then train a neural network to reverse the process. Remarkably, predicting the added noise ε is mathematically equivalent to estimating the Stein score function ∇_x log p_t(x) — the vector field pointing back toward higher-density data manifolds! Flow Matching generalizes this into straighter ODE paths.",
            "L_simple = E_{t, x₀, ε}[ ‖ε − ε_θ(√ᾱ_t x₀ + √(1−ᾱ_t) ε, t)‖² ]   ·   s_θ(x_t, t) ≈ ∇_x log p_t(x_t)",
            "Classifier-Free Guidance (CFG) interpolates conditional and unconditional score predictions to trade sample diversity for sharp prompt fidelity — the workhorse behind modern image, audio, and video generation."),

        // ==================== ARC 5: Post-Training, Scaling & Evaluation ====================
        new(29, "chinchilla-scaling", "Post-Training, Scaling & Evaluation", "Chinchilla Scaling Laws & Compute-Optimal Training",
            ["double-descent"],
            "Pretraining loss follows remarkably smooth power laws in model parameters N, training tokens D, and compute C ≈ 6ND. Hoffmann et al. (Chinchilla) showed earlier LLMs were dramatically undertrained: for a fixed training compute budget, parameters and tokens should scale roughly equally (~20 tokens per parameter).",
            "L(N, D) ≈ E + A / N^α + B / D^β   ·   Compute-optimal training: D_opt ≈ 20 · N",
            "Crucial twist for production: Chinchilla optimizes TRAINING compute only! When a model will serve billions of inference requests, it pays massively to 'overtrain' smaller models on 100–1000× more tokens (Llama 3, Qwen, Gemma) to slash serving cost."),

        new(30, "rlhf-ppo", "Post-Training, Scaling & Evaluation", "RLHF, Reward Models & Reward Hacking",
            ["kl-cross-entropy"],
            "Supervised fine-tuning (SFT) imitates demonstrations but cannot easily distinguish 'slightly better' from 'subtle failure'. RLHF fits a Bradley–Terry reward model r_φ(x, y) on human pairwise preferences, then optimizes the policy with PPO while penalizing reverse KL against the frozen reference policy π_ref to stop the model from exploiting loopholes in r_φ (Goodhart's law in action!).",
            "max_π E_{y ~ π(·|x)}[ r_φ(x, y) − β · D_KL(π(·|x) ‖ π_ref(·|x)) ]",
            "The KL penalty β is the safety leash: too small and the model games verbosity/formatting quirks of the reward model; too large and it refuses to improve past SFT."),

        new(31, "dpo", "Post-Training, Scaling & Evaluation", "Direct Preference Optimization (DPO)",
            ["rlhf-ppo", "kl-cross-entropy"],
            "DPO notices that the KL-regularized RLHF objective has a closed-form optimal policy linking reward directly to the log-ratio of π and π_ref! Substituting that identity into the Bradley–Terry preference loss eliminates the separate reward model and unstable PPO loop completely, turning preference alignment into a clean supervised binary cross-entropy loss.",
            "L_DPO = −E[ log σ( β log(π_θ(y_w|x)/π_ref(y_w|x)) − β log(π_θ(y_l|x)/π_ref(y_l|x)) ) ]",
            "DPO is dramatically simpler and cheaper to run than PPO, though pure offline DPO can struggle with out-of-distribution drift compared to online/iterative preference generation."),

        new(32, "grpo-reasoning", "Post-Training, Scaling & Evaluation", "GRPO & Verifiable-Reward Reasoning",
            ["rlhf-ppo", "dpo"],
            "For math, code, and formal logic, you don't need a noisy neural reward model — a compiler or test suite provides an exact, unhackable binary reward! Group Relative Policy Optimization (GRPO) drops the heavy PPO value critic too: for each prompt, sample a group of G completions, normalize each reward against the group mean/std to form advantages, and update with clipped policy ratios.",
            "A_i = (r_i − mean(r_1…r_G)) / (std(r_1…r_G) + ε)",
            "Dropping the critic cuts RL memory nearly in half while letting models spontaneously emerge self-verification, backtracking, and test-time compute scaling."),

        new(33, "speculative-decoding", "Post-Training, Scaling & Evaluation", "Speculative Decoding: Free Speedup via Exact Verification",
            ["kv-cache-decoding"],
            "Because autoregressive decoding is memory-bandwidth-bound, scoring K candidate tokens in parallel takes almost the same GPU time as generating 1 token! Speculative decoding uses a tiny fast draft model q to propose K tokens, then lets the large target model p verify all K in one parallel forward pass using rejection sampling — mathematically guaranteeing the EXACT same output distribution as p alone!",
            "Accept draft token x with prob min(1, p(x) / q(x)); on rejection, sample from norm(max(0, p − q))",
            "Often yields 2–3× lower latency with zero quality degradation — and pairs naturally with tree-based drafting (Medusa, Eagle) or prompt-lookup drafting in code/editing tasks."),

        new(34, "quantization", "Post-Training, Scaling & Evaluation", "Quantization: INT8, FP8 & NF4 Mechanics",
            ["kv-cache-decoding", "lora"],
            "Because LLM decoding is bound by reading weights from VRAM, cutting weights from FP16 (16-bit) to INT4/NF4 (4-bit) slashes memory footprint and speeds up token generation nearly linearly. The main enemy is outlier activation channels (large-magnitude features in ~0.1% of dimensions) that blow up uniform quantization grids.",
            "x_q = round(x / s) + z   ·   AWQ / SmoothQuant migrate outlier scale from activations into weights",
            "Weight-only 4-bit quantization (AWQ/GPTQ) preserves almost all quality on large models; FP8 shines on Hopper/Blackwell GPUs for both training and high-batch compute-bound serving."),

        new(35, "rag-eval-pitfalls", "Post-Training, Scaling & Evaluation", "RAG, Hybrid Retrieval & LLM Evaluation Pitfalls",
            ["calibration-scoring", "multiple-testing-fdr"],
            "Dense vector embeddings capture semantic paraphrase brilliantly but often miss exact identifiers, product codes, and rare proper nouns where lexical BM25 excels. Combining both via Reciprocal Rank Fusion + a cross-encoder reranker beats either alone. Meanwhile, evaluating LLM pipelines is riddled with contamination, prompt sensitivity, and LLM-as-judge position/verbosity bias.",
            "RRF(d) = Σ_r 1 / (k + rank_r(d))   (typically k = 60)",
            "Treat evals like unit + statistical tests: separate retrieval recall from generation faithfulness, randomize pair order for LLM judges, and always report confidence intervals over paired prompts rather than single-run averages."),
    ];

    private static readonly Dictionary<string, int> IndexById =
        All.Select((c, i) => (c.Id, i)).ToDictionary(x => x.Id, x => x.i, StringComparer.Ordinal);

    public static int FindIndex(string id) =>
        IndexById.TryGetValue(id, out var idx) ? idx : -1;

    public static MlConceptEntry? FindById(string id) =>
        FindIndex(id) is >= 0 and var idx ? All[idx] : null;
}
