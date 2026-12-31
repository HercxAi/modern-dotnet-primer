using System.Numerics.Tensors;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

namespace Primer.Samples.Runtime;

/// <summary>
/// Tensor primitives and Microsoft.Extensions.AI samples that run without a live model endpoint.
/// </summary>
public static class AiAndTensorSamples
{
    public static float Example_CosineSimilarityFloat()
    {
        ReadOnlySpan<float> left = [1, 2, 3];
        ReadOnlySpan<float> right = [4, 5, 6];
        return TensorPrimitives.CosineSimilarity(left, right);
    }

    public static double Example_CosineSimilarityDouble()
    {
        ReadOnlySpan<double> left = [1, 2, 3];
        ReadOnlySpan<double> right = [4, 5, 6];
        return TensorPrimitives.CosineSimilarity(left, right);
    }

    public static float Example_TensorPrimitivesSum()
    {
        ReadOnlySpan<float> values = [1.5f, 2.5f, 3.0f];
        return TensorPrimitives.Sum(values);
    }

    public static int Example_TensorReshape()
    {
        Tensor<int> tensor = Tensor.Create([1, 2, 3], [1, 3]);
        Tensor<int> reshaped = tensor.Reshape([3, 1]);
        return (int)reshaped.Lengths[0];
    }

    public static int Example_TensorSlice()
    {
        Tensor<int> tensor = Tensor.Create([1, 2, 3], [3, 1]);
        Tensor<int> slice = tensor.Slice(1.., ..);
        return (int)slice.FlattenedLength;
    }

    public static int Example_TensorAdd()
    {
        Tensor<int> tensor = Tensor.Create([1, 2, 3], [1, 3]);
        Tensor<int> added = Tensor.Add(tensor, 1);
        return added[0, 2];
    }

    public static async Task<string> Example_ChatClientAbstraction()
    {
        IChatClient client = new EchoChatClient();
        var response = await client.GetResponseAsync("What is AI?");
        return response.Text;
    }

    public static async Task<string> Example_ChatHistory()
    {
        IChatClient client = new EchoChatClient();
        List<ChatMessage> history =
        [
            new(ChatRole.System, "You are a helpful assistant."),
            new(ChatRole.User, "Ping"),
        ];
        var response = await client.GetResponseAsync(history);
        history.AddMessages(response);
        return history.Count.ToString();
    }

    public static async Task<string> Example_StreamingChat()
    {
        IChatClient client = new EchoChatClient();
        var text = string.Empty;
        await foreach (var update in client.GetStreamingResponseAsync("stream"))
        {
            text += update.Text;
        }

        return text;
    }

    public static async Task<string> Example_ChatClientBuilderMiddleware()
    {
        IChatClient client = new EchoChatClient()
            .AsBuilder()
            .Use(inner => inner)
            .Build();

        var response = await client.GetResponseAsync("middleware");
        return response.Text;
    }
}

/// <summary>
/// Deterministic in-process chat client so samples and tests do not need API keys.
/// </summary>
public sealed class EchoChatClient : IChatClient
{
    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var last = messages.LastOrDefault()?.Text ?? string.Empty;
        return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, $"echo:{last}")));
    }

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var last = messages.LastOrDefault()?.Text ?? string.Empty;
        yield return new ChatResponseUpdate(ChatRole.Assistant, $"echo:{last}");
        await Task.CompletedTask;
    }

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceType == typeof(EchoChatClient) ? this : null;

    public void Dispose()
    {
    }
}
