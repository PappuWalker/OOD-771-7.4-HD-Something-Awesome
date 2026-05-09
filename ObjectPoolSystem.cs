using System;
using System.Collections.Generic;
using SplashKitSDK;

namespace ParticleSystemOptimization
{
    public interface IPoolable
    {
        bool IsActive { get; set; }
        void Reset();
    }

    public class ObjectPool<T> where T : IPoolable, new()
    {
        private readonly Stack<T> _pool = new Stack<T>();

        public T Get()
        {
            if (_pool.Count > 0)
            {
                T obj = _pool.Pop();
                obj.Reset();
                return obj;
            }
            return new T();
        }

        public void ReturnToPool(T obj)
        {
            _pool.Push(obj);
        }
    }

    public class SplashParticle : IPoolable
    {
        public double X { get; set; }
        public double Y { get; set; }
        public bool IsActive { get; set; }

        public void Reset()
        {
            X = 0;
            Y = 0;
            IsActive = true;
        }

        public void UpdateAndDraw()
        {
            if (!IsActive) return;
            
            Y += 5;
            SplashKit.FillCircle(Color.White, X, Y, 4);

            if (Y > SplashKit.ScreenHeight()) 
            {
                IsActive = false; 
            }
        }
    }

    public class Program
    {
        public static void Main()
        {
            Window window = new Window("HD Object Pool", 800, 600);
            
            ObjectPool<SplashParticle> particlePool = new ObjectPool<SplashParticle>();
            List<SplashParticle> activeParticles = new List<SplashParticle>();

            while (!window.CloseRequested)
            {
                SplashKit.ProcessEvents();
                SplashKit.ClearScreen(Color.Black);

                if (SplashKit.MouseDown(MouseButton.LeftButton))
                {
                    for(int i = 0; i < 5; i++) 
                    {
                        SplashParticle p = particlePool.Get();
                        p.X = SplashKit.MouseX() + (SplashKit.Rnd() * 20 - 10);
                        p.Y = SplashKit.MouseY() + (SplashKit.Rnd() * 20 - 10);
                        activeParticles.Add(p);
                    }
                }

                for (int i = activeParticles.Count - 1; i >= 0; i--)
                {
                    activeParticles[i].UpdateAndDraw();

                    if (!activeParticles[i].IsActive)
                    {
                        particlePool.ReturnToPool(activeParticles[i]);
                        activeParticles.RemoveAt(i);
                    }
                }

                SplashKit.RefreshScreen(60);
            }
        }
    }
}