using System.Reflection;

namespace _26Demo_Reflection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String path = @"D:\C#\25Demo_CmathLib\bin\Debug\net10.0\25Demo_CmathLib.dll";

            Assembly asm = Assembly.LoadFrom(path); // check loadform means what ?

            Type[] allTypes = asm.GetTypes();

            for (int i = 0; i < allTypes.Length; i++)
            {
                Type type = allTypes[i];
                //Console.WriteLine(type.FullName);  //Cmath

                MethodInfo[] allMethods = type.GetMethods();

                for (int j = 0; j < allMethods.Length; j++)
                                {
                    String methodSignature = "";
                    MethodInfo method = allMethods[j];

                    methodSignature = methodSignature + method.ReturnType.ToString() + " " + method.Name + "(";

                    ParameterInfo[] allParameters = method.GetParameters();

                    for (int k = 0; k < allParameters.Length; k++)
                                        {
                                       ParameterInfo currentPara = allParameters[k];
                        methodSignature = methodSignature + currentPara.ParameterType.ToString() + " " + currentPara.Name + ",";
                                        }

                    methodSignature = methodSignature.TrimEnd(',');
                    methodSignature = methodSignature + ")";

                    Console.WriteLine(methodSignature);


                }
            }

            


        }
    }

    
}
