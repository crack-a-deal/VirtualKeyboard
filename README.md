# Virtual UI Keyboard

Virtual UI Keyboard — это расширяемый, data-driven модуль виртуальной клавиатуры для Unity, построенный с фокусом на:
- масштабируемость
- тестируемость
- минимизацию жёстких зависимостей
- чистое разделение ответственности
- editor-driven конфигурацию

Проект демонстрирует подход к построению UI-систем как самостоятельного архитектурного модуля.

<img width="1598" height="889" alt="screen" src="https://github.com/user-attachments/assets/1d2f2423-a923-4edb-94e8-819dab6a5c18" />

## Transformer System

Output символа зависит от состояния модификаторов.

Реализован интерфейс:
```
public interface IKeyTransformer
{
    bool CanTransorm(KeyboardState state);
    public string Transform(string input, KeyData data);
}
```

Реализованные трансформеры:
- Shift
- CapsLock
- Alt
