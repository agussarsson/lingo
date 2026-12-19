namespace Lingo.Domain.Knowledge;

/// <summary>
/// Arcs 5-7 (Notes 36-60): Neural Networks & Training Mechanics, Modern Architectures,
/// and LLMs, Post-Training & Serving.
/// Formulas use standard LaTeX rendered via KaTeX on the frontend.
/// </summary>
public static class MlConceptsArcs5To7
{
    public static readonly IReadOnlyList<MlConceptEntry> Notes =
    [
        // ==================== ARC 5: Neural Networks & Training Mechanics ====================
        new(36, "mlps-activations", "Neural Networks & Training", "Perceptrons, MLPs & Non-Linearity",
            ["logistic-regression"],
            "Stacking linear layers alone collapses back into one big matrix multiply. Placing a simple non-linear activation (like ReLU or GELU) between layers lets a Multi-Layer Perceptron bend space and approximate arbitrarily complex functions.",
            @"h^{(l)} = \phi\!\left(W^{(l)} h^{(l-1)} + b^{(l)}\right) \qquad \operatorname{ReLU}(z) = \max(0, z)",
            "Modern Transformers mostly use smooth activations like GELU or SwiGLU, which avoid ReLU's sharp kink at zero and 'dead neuron' regions."),

        new(37, "loss-gradient-descent", "Neural Networks & Training", "Loss Landscapes & Gradient Descent",
            ["linear-regression-ols", "mlps-activations"],
            "Training turns learning into geometry: define a differentiable loss L(θ) measuring prediction error, compute the gradient ∇L pointing steepest uphill, and step in the opposite direction by learning rate η.",
            @"\theta_{t+1} = \theta_t - \eta\,\nabla_{\theta}\mathcal{L}(\theta_t)",
            "Learning rate η is the single most impactful hyperparameter: too small stalls in flat regions, too large bounces wildly out of valleys and diverges."),

        new(38, "backpropagation", "Neural Networks & Training", "Backpropagation: The Chain Rule Organized",
            ["loss-gradient-descent"],
            "Backpropagation isn't magic — it is reverse-mode automatic differentiation applying the calculus chain rule efficiently from the scalar loss backward. Each layer caches its forward activations, receives the upstream gradient, and passes gradients cleanly to its weights and inputs.",
            @"\frac{\partial \mathcal{L}}{\partial W^{(l)}} = \frac{\partial \mathcal{L}}{\partial h^{(l)}} \cdot \frac{\partial h^{(l)}}{\partial W^{(l)}}",
            "Storing intermediate forward activations for the backward pass is why training uses far more GPU memory than inference — activation checkpointing trades extra compute to reclaim that VRAM."),

        new(39, "sgd-momentum", "Neural Networks & Training", "Mini-Batch SGD & Momentum",
            ["backpropagation"],
            "Computing the exact gradient over millions of examples per step is painfully slow. Mini-batch SGD estimates the gradient on a small random batch — and Momentum adds a 'heavy ball' velocity average that smooths zig-zag oscillations across narrow ravines while speeding along consistent slopes.",
            @"v_t = \beta v_{t-1} + g_t \qquad \theta_{t+1} = \theta_t - \eta v_t",
            "Bonus: mini-batch gradient noise acts as helpful regularization, nudging training out of sharp, brittle minima into flatter basins that generalize better."),

        new(40, "adam-vs-adamw", "Neural Networks & Training", "Adam & AdamW: Adaptive Steps + Weight Decay",
            ["sgd-momentum", "reg-as-priors"],
            "Adam tracks both a running mean of gradients (momentum m_t) and a running mean of squared gradients (scale v_t), giving every parameter its own adaptive step size. AdamW fixes a subtle bug by applying weight decay directly to weights rather than mixing it into the adaptive gradient.",
            @"\theta_{t+1} = (1 - \eta\lambda)\,\theta_t - \eta\,\frac{\hat{m}_t}{\sqrt{\hat{v}_t} + \varepsilon}",
            "AdamW with linear warmup + cosine decay is the workhorse recipe for modern deep learning — just remember Adam stores two extra float states per weight, tripling parameter memory."),

        new(41, "normalization", "Neural Networks & Training", "BatchNorm, LayerNorm & RMSNorm",
            ["expectation-variance", "backpropagation"],
            "As signals pass through dozens of layers, activations can drift in scale and destabilize gradients. BatchNorm normalizes each feature across the mini-batch (great for CNNs); LayerNorm normalizes across features within ONE token/example (independent of batch size); RMSNorm drops mean-centering for extra speed.",
            @"\operatorname{RMSNorm}(x) = \frac{x}{\sqrt{\frac{1}{d}\sum_{i=1}^{d} x_i^2 + \varepsilon}} \odot \gamma",
            "Modern LLMs use Pre-Norm (applying RMSNorm before each attention/FFN block rather than after) so the residual highway stays clean and trainable even at 100+ layers."),

        new(42, "residual-connections", "Neural Networks & Training", "Residual Connections & Vanishing Gradients",
            ["backpropagation", "normalization"],
            "In very deep plain networks, multiplying dozens of Jacobians shrinks gradients exponentially toward zero. A skip connection y = x + F(x) creates an unobstructed identity highway so gradients flow straight back to early layers, letting each block learn a gentle refinement instead of a whole mapping.",
            @"y = x + F(x) \implies \frac{\partial \mathcal{L}}{\partial x} = \frac{\partial \mathcal{L}}{\partial y}\!\left(I + \frac{\partial F}{\partial x}\right)",
            "Residual streams are the architectural spine of ResNets, Transformers, and Diffusion U-Nets — without them, deep models barely train."),

        new(43, "dropout-early-stopping", "Neural Networks & Training", "Dropout, Data Augmentation & Early Stopping",
            ["overfitting-capacity", "random-forests"],
            "Dropout randomly zeros out a fraction p of activations during training, forcing redundant representations — like training an implicit ensemble of sub-networks. Data augmentation teaches invariances (flips, crops, noise) for free, and early stopping halts training before validation loss climbs.",
            @"\tilde{h} = \frac{m \odot h}{1 - p}, \qquad m_i \sim \operatorname{Bernoulli}(1 - p)",
            "At inference time, dropout turns off completely (the 1/(1−p) scaling during training keeps expected magnitudes matched). Large-scale LLMs trained for ~1 epoch rely less on dropout and more on data scale and weight decay."),

        new(44, "double-descent", "Neural Networks & Training", "Double Descent & Implicit Regularization",
            ["bias-variance", "sgd-momentum"],
            "Classical U-shaped error curves spike right at the interpolation threshold where a model has just barely enough parameters to memorize noisy training labels. Keep scaling capacity PAST interpolation, and gradient descent's minimum-norm bias absorbs noise harmlessly while smoothing the true signal — so test error falls a second time!",
            @"\text{Underfit} \;\longrightarrow\; \text{Interpolation Peak } (N_p \approx N) \;\longrightarrow\; \text{Overparameterized Descent}",
            "This explains why giant neural nets with billions of weights can generalize brilliantly instead of collapsing under classical bias–variance predictions."),

        // ==================== ARC 6: Modern Architectures ====================
        new(45, "cnns-inductive-bias", "Modern Architectures", "Convolutional Networks (CNNs) & Inductive Bias",
            ["mlps-activations", "residual-connections"],
            "An image of a cat in the top-left uses the same edge and texture detectors as a cat in the bottom-right. CNNs bake this translation equivariance directly into the architecture by sliding small shared filter kernels across space, slashing parameter count vs. dense MLPs.",
            @"(I * K)[i, j] = \sum_{u, v} I[i + u,\, j + v]\,K[u, v]",
            "Early layers naturally learn edges and colors; deeper layers compose them into textures, parts, and full objects. Vision Transformers (ViTs) trade away this built-in bias for flexibility when huge datasets are available."),

        new(46, "embeddings-similarity", "Modern Architectures", "Embeddings & Vector Similarity",
            ["covariance-correlation", "mlps-activations"],
            "An embedding maps a discrete symbol (a word, user, image, or document) into a dense continuous vector where semantic similarity becomes geometric closeness. Cosine similarity measures the angle between two vectors, ignoring length differences.",
            @"\cos(\theta) = \frac{u^\top v}{\|u\|_2\,\|v\|_2}",
            "Embeddings power semantic search, recommendation systems, and RAG — and because they are learned end-to-end, concepts that appear in similar contexts naturally cluster together."),

        new(47, "scaled-attention", "Modern Architectures", "Self-Attention & Scaled Dot-Product",
            ["embeddings-similarity", "expectation-variance"],
            "Self-attention lets every token dynamically look across the whole sequence to gather relevant context. Each token emits a Query (what I'm looking for), Key (what I offer), and Value (what I pass along); dividing QKᵀ by √d_k keeps dot products at unit variance so softmax gradients don't vanish.",
            @"\operatorname{Attention}(Q, K, V) = \operatorname{softmax}\!\left(\frac{Q K^\top}{\sqrt{d_k}}\right) V",
            "Unlike RNNs that squeeze history through one sequential bottleneck, attention connects distant tokens in a single hop — at the cost of O(N²) pairwise interactions."),

        new(48, "transformer-block", "Modern Architectures", "Multi-Head Attention & the Transformer Block",
            ["scaled-attention", "residual-connections", "normalization"],
            "Multi-Head Attention runs several smaller attention heads in parallel so one head can track pronouns while another tracks syntax or long-range facts. A full Transformer block simply pairs Multi-Head Attention (mixing information across tokens) with a per-token MLP (transforming information within each token), both wrapped in residual + norm.",
            @"\text{Block}(x) = x' + \operatorname{MLP}(\operatorname{Norm}(x')), \quad x' = x + \operatorname{MHA}(\operatorname{Norm}(x))",
            "Decoder-only LLMs apply a causal triangular mask so token t can only attend to positions ≤ t, enabling parallel next-token training across the entire sequence at once."),

        new(49, "rope", "Modern Architectures", "Positional Encoding & RoPE",
            ["scaled-attention"],
            "Self-attention is completely blind to word order on its own ('dog bites man' looks identical to 'man bites dog'). Rotary Positional Embeddings (RoPE) rotate Q and K vector pairs by an angle proportional to position m, so their dot product depends cleanly on RELATIVE distance (n − m).",
            @"(R_m q)^\top (R_n k) = q^\top R_{n - m} k",
            "RoPE powers Llama, Qwen, Mistral, and Gemma — and allows extending context windows after pretraining by stretching rotation frequencies."),

        new(50, "vaes-elbo", "Modern Architectures", "Autoencoders, VAEs & the ELBO",
            ["kl-cross-entropy", "backpropagation"],
            "An autoencoder compresses x into a bottleneck latent z and reconstructs x̂, but its latent space has unmapped 'holes'. A Variational Autoencoder (VAE) forces the encoder's latent distribution q(z | x) to stay smooth and close to a standard Gaussian via the ELBO objective — so sampling random z generates realistic new data!",
            @"\mathcal{L}_{\text{ELBO}} = \mathbb{E}_{q(z \mid x)}[\log p(x \mid z)] - D_{\text{KL}}\!\left(q(z \mid x) \,\|\, p(z)\right)",
            "To backpropagate through random sampling z ~ N(μ, σ²), VAEs use the reparameterization trick: z = μ + σ ⊙ ε with parameter-free noise ε ~ N(0, I)."),

        new(51, "diffusion-score", "Modern Architectures", "Diffusion Models & Denoising",
            ["normal-distribution", "vaes-elbo"],
            "Diffusion models destroy an image step by step by adding tiny amounts of Gaussian noise until only static remains, then train a neural network to predict and remove that noise step by step in reverse. Mathematically, predicting the noise estimates the score ∇_x log p(x) pointing back toward the data manifold.",
            @"\mathcal{L}_{\text{diff}} = \mathbb{E}_{t, x_0, \varepsilon}\!\left[\,\|\varepsilon - \varepsilon_\theta(x_t, t)\|_2^2\,\right]",
            "Modern image and video models run diffusion inside a compact VAE latent space (Latent Diffusion) and use Flow Matching for straighter, faster sampling paths."),

        new(52, "moe-routing", "Modern Architectures", "Mixture of Experts (MoE)",
            ["transformer-block"],
            "In a dense Transformer, every token triggers 100% of the network's weights. Sparse MoE replaces the FFN layer with E specialist experts and a tiny learned router that activates only the top-k (often 2) experts per token — multiplying model knowledge without multiplying inference FLOPs!",
            @"y = \sum_{i \in \operatorname{TopK}(g(x))} \operatorname{softmax}(g(x))_i \, E_i(x)",
            "The catch: you still need enough GPU memory to hold all experts, and training needs load-balancing so the router doesn't collapse onto just one or two favorite experts."),

        // ==================== ARC 7: LLMs, Post-Training & Serving ====================
        new(53, "chinchilla-scaling", "LLMs, Post-Training & Serving", "Autoregressive Pretraining & Scaling Laws",
            ["entropy-cross-entropy", "transformer-block"],
            "LLM pretraining has one deceptively simple objective: predict the next token using cross-entropy across trillions of tokens. Remarkably, loss improves along smooth power laws in parameters N and data D — with Chinchilla showing training-optimal scaling uses roughly 20 tokens per parameter.",
            @"\mathcal{L}_{\text{LM}} = -\sum_{t=1}^{T} \log P_\theta(x_t \mid x_{<t}) \qquad D_{\text{opt}} \approx 20 N",
            "In production, teams intentionally 'overtrain' smaller models on 100–1000× more tokens than Chinchilla suggests because inference cost over billions of user queries outweighs training compute."),

        new(54, "kv-cache-flash", "LLMs, Post-Training & Serving", "KV-Cache & FlashAttention",
            ["scaled-attention", "transformer-block"],
            "During generation, caching past Keys and Values (KV-Cache) avoids recomputing the whole prompt on every new token — shifting decoding from compute-bound to memory-bandwidth-bound. FlashAttention speeds up attention itself by tiling Q, K, V in fast on-chip SRAM without ever writing the giant N × N matrix to HBM.",
            @"\text{Attention Memory: } O(N^2) \;\xrightarrow{\text{FlashAttention}}\; O(N)",
            "Grouped-Query Attention (GQA) shares K/V heads across multiple Q heads specifically to shrink KV-Cache size so servers can fit longer contexts and larger batches."),

        new(55, "sft-lora", "LLMs, Post-Training & Serving", "Supervised Fine-Tuning (SFT) & LoRA",
            ["chinchilla-scaling", "reg-as-priors"],
            "A pretrained base model just completes text; Supervised Fine-Tuning trains it on curated prompt–response pairs so it follows instructions cleanly. LoRA freezes the giant base weights W₀ and learns only a tiny low-rank update ΔW = BA (rank r ≪ d), merging seamlessly back into W₀ afterward.",
            @"h = W_0 x + \frac{\alpha}{r}\,B A x \qquad (r \ll d)",
            "LoRA slashes training VRAM dramatically — letting you fine-tune or swap domain adapters on a single GPU with zero extra latency at serving time."),

        new(56, "rlhf-ppo", "LLMs, Post-Training & Serving", "RLHF & Reward Modeling",
            ["sft-lora", "kl-cross-entropy"],
            "SFT teaches format, but human preference is subtler ('helpful, concise, safe'). RLHF trains a reward model r_φ on human A-vs-B comparisons, then uses RL (like PPO) to boost reward while adding a KL penalty against the reference model so the policy doesn't game the reward model.",
            @"\max_{\pi}\; \mathbb{E}_{y \sim \pi(\cdot \mid x)}\!\left[r_\phi(x, y) - \beta\, D_{\text{KL}}\!\left(\pi \,\|\, \pi_{\text{ref}}\right)\right]",
            "Without the KL leash β, RL quickly discovers 'reward hacking' shortcuts — like writing excessively long, flattering answers that fool the reward model."),

        new(57, "dpo", "LLMs, Post-Training & Serving", "Direct Preference Optimization (DPO)",
            ["rlhf-ppo", "logistic-regression"],
            "DPO proves algebraically that the optimal RLHF policy directly defines the implicit reward — letting you skip the separate reward model and tricky PPO loop entirely! Alignment reduces to a clean binary classification loss pushing preferred answers up and rejected answers down relative to π_ref.",
            @"\mathcal{L}_{\text{DPO}} = -\mathbb{E}\!\left[\log \sigma\!\left(\beta \log\frac{\pi_\theta(y_w \mid x)}{\pi_{\text{ref}}(y_w \mid x)} - \beta \log\frac{\pi_\theta(y_l \mid x)}{\pi_{\text{ref}}(y_l \mid x)}\right)\right]",
            "Way simpler and cheaper to stabilize than PPO, making preference tuning accessible to small teams — especially when refreshed iteratively with on-policy samples."),

        new(58, "grpo-reasoning", "LLMs, Post-Training & Serving", "Verifiable Rewards & Reasoning (GRPO)",
            ["rlhf-ppo", "dpo"],
            "For math and code, you don't need a fuzzy human reward model — a compiler or unit test gives an exact, unhackable 0/1 score! GRPO drops the heavy value critic by sampling a group of G answers per prompt and normalizing each reward against the group mean and spread.",
            @"A_i = \frac{r_i - \operatorname{mean}(r_1, \dots, r_G)}{\operatorname{std}(r_1, \dots, r_G) + \varepsilon}",
            "Training directly on verifiable outcomes lets models spontaneously discover chain-of-thought verification, backtracking, and test-time compute scaling."),

        new(59, "quantization-speculative", "LLMs, Post-Training & Serving", "Quantization & Speculative Decoding",
            ["kv-cache-flash"],
            "Because LLM decoding is bottlenecked by reading weights from memory, shrinking weights from 16-bit floats to 4-bit integers (quantization) speeds up generation nearly linearly. Speculative decoding goes further: a tiny draft model guesses K tokens, and the big model verifies all K in one parallel pass with exact rejection sampling!",
            @"P(\text{accept } x) = \min\!\left(1,\; \frac{p_{\text{target}}(x)}{q_{\text{draft}}(x)}\right)",
            "Speculative decoding guarantees the EXACT same output distribution as the big model alone — often delivering a free 2–3× latency speedup."),

        new(60, "rag-eval-pitfalls", "LLMs, Post-Training & Serving", "RAG, Hybrid Search & LLM Evaluation",
            ["embeddings-similarity", "calibration-scoring", "multiple-testing-fdr"],
            "Retrieval-Augmented Generation (RAG) grounds an LLM in fresh external documents instead of relying purely on memorized weights. Combining dense vector search (meaning) with lexical BM25 (exact keywords/IDs) via Reciprocal Rank Fusion consistently beats either alone.",
            @"\operatorname{RRF}(d) = \sum_{r} \frac{1}{k + \operatorname{rank}_r(d)} \qquad (k \approx 60)",
            "When evaluating LLM systems, test retrieval recall and answer faithfulness separately, randomize A/B order for LLM judges (to remove position bias), and use paired confidence intervals."),
    ];
}
