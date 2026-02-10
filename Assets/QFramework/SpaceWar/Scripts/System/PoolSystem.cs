using System.Collections.Generic;
using UnityEngine;
using QFramework;

namespace QFramework.SpaceWar
{
    public interface IPoolSystem : ISystem
    {
        GameObject Allocate(string name);
        void Recycle(string name, GameObject obj);
    }

    public class PoolSystem : AbstractSystem, IPoolSystem
    {
        // 存储池子的字典，Key是名字（如"Bullet"），Value是空闲物体的堆栈
        private Dictionary<string, Stack<GameObject>> mPools = new Dictionary<string, Stack<GameObject>>();
        private Transform mPoolRoot;

        protected override void OnInit()
        {
            // 创建一个隐藏的根节点，用来存放不显示的池中物体
            mPoolRoot = new GameObject("PoolRoot").transform;
            Object.DontDestroyOnLoad(mPoolRoot);
        }

        public GameObject Allocate(string name)
        {
            if (mPools.ContainsKey(name) && mPools[name].Count > 0)
            {
                var obj = mPools[name].Pop();
                obj.SetActive(true);
                return obj;
            }

            // 如果池子里没有，就从 Resources 加载
            var prefab = Resources.Load<GameObject>(name);
            return Object.Instantiate(prefab);
        }

        public void Recycle(string name, GameObject obj)
        {
            if (!mPools.ContainsKey(name))
            {
                mPools[name] = new Stack<GameObject>();
            }

            obj.SetActive(false);
            obj.transform.SetParent(mPoolRoot);
            mPools[name].Push(obj);
        }
    }
}