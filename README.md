# Repaso — Herencia y Polimorfismo: Figuras Geométricas

## Consigna

Ya está armada la clase abstracta `Figura` y el `Program.cs` que las usa
a todas de forma polimórfica (sin importarle de qué tipo específico es
cada una). Tu trabajo es completar las 3 clases hijas.

En cada archivo (`Circulo.cs`, `Rectangulo.cs`, `Triangulo.cs`) vas a
encontrar un método `CalcularArea()` con un `throw new NotImplementedException();`
en vez de código real — ese es el marcador de "esto lo tenés que hacer vos".
Reemplazalo por el cálculo correcto.

Fórmulas:
- Círculo: `π * radio²` (usá `Math.PI`, no escribas el valor a mano)
- Rectángulo: `base * altura`
- Triángulo: `(base * altura) / 2`

## Cómo probar que funciona

Corré el programa (`dotnet run`). Si completaste bien las 3 clases, vas
a ver las 3 figuras con su área calculada, y el área total sumada al final,
sin ningún error.

## Cuando termines

```
git add .
git commit -m "Completo CalcularArea en las 3 figuras"
git push
```
