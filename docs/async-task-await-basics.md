# C# async、Task 与 await 入门

## 一句话理解

- `Task` 表示一项操作的完成状态；`Task<T>` 还会提供一个 `T` 类型的结果。
- `async` 标记一个方法，使方法内部可以使用 `await`。
- `await` 等待一个可等待的操作完成，然后从下一句继续执行。

等待期间，方法会暂停，但通常不会占着线程忙等。`await` 不保证切换到另一个线程。

## 异步方法与调用

例如，连接设备需要等待网络操作完成：

```csharp
public async Task ConnectAsync(CancellationToken token)
{
    await _tcp.ConnectAsync(_ip, _port, token);
    _stream = _tcp.GetStream();
}
```

`ConnectAsync` 返回 `Task`，表示连接操作何时完成。连接成功后，方法继续执行并取得网络流；如果连接失败或取消，异常会在 `await` 处抛出。

调用方使用 `await`，确保连接完成后再发送指令：

```csharp
await connection.ConnectAsync(token);
await connection.WriteAsync("OUTP ON", token);
```

如果一个方法要等待下一层异步操作，通常它也返回 `Task`，并使用 `await`：

```csharp
async Task StartInstrumentAsync(CancellationToken token)
{
    await connection.ConnectAsync(token);
    await connection.WriteAsync("OUTP ON", token);
}
```

在 WinForms 中，事件处理器可以使用 `async void`：

```csharp
private async void connectButton_Click(object sender, EventArgs e)
{
    try
    {
        await StartInstrumentAsync(_cts.Token);
        statusLabel.Text = "已连接";
    }
    catch (Exception ex)
    {
        statusLabel.Text = $"操作失败：{ex.Message}";
    }
}
```

普通方法应返回 `Task` 或 `Task<T>`，不要使用 `async void`，这样调用方才能等待操作并处理异常。

## `Task` 与 `Task<T>`

无结果的异步方法返回 `Task`：

```csharp
public async Task SendAsync(byte[] bytes, CancellationToken token)
{
    await _stream.WriteAsync(bytes, token);
}
```

有结果的异步方法返回 `Task<T>`，并提供一个 `T` 类型的结果：

```csharp
public async Task<string> ReadAsync(CancellationToken token)
{
    string reply = await ReadResponseAsync(token);
    return reply;
}
```

`async Task` 方法执行到末尾时，会让它代表的 `Task` 完成，不需要写 `return`。`async Task<T>` 则必须返回一个结果值。

## 什么时候可以不写 `async` 和 `await`

如果方法只是把另一个异步操作的 `Task` 原样交给调用方，可以直接返回它：

```csharp
public Task ConnectAsync(CancellationToken token)
{
    return _tcp.ConnectAsync(_ip, _port, token);
}
```

也可以使用表达式体：

```csharp
public Task ConnectAsync(CancellationToken token)
    => _tcp.ConnectAsync(_ip, _port, token);
```

如果等待操作完成后还要做其他工作，就使用 `async` 和 `await`：

```csharp
public async Task ConnectAsync(CancellationToken token)
{
    await _tcp.ConnectAsync(_ip, _port, token);
    _stream = _tcp.GetStream();
}
```

## 实用规则

1. 同步方法通常返回 `void` 或实际结果类型。
2. 普通异步方法通常返回 `Task` 或 `Task<T>`。
3. 需要等异步操作完成后再继续，就使用 `await`。
4. 只转交下层异步操作时，可以直接返回它的 `Task`，不必加 `async`。
5. 不要在 UI 线程用 `.Wait()`、`.Result` 或 `Thread.Sleep` 等待；使用 `await` 和 `await Task.Delay(...)`。
6. `async void` 通常只用于事件处理器。
7. 不要启动异步操作后丢弃它的 `Task`；否则调用方无法正常等待或处理异常。
