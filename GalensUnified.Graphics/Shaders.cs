using Silk.NET.OpenGL;

namespace GalensUnified.Graphics;

public static class Shaders
{
    public record ShaderScript(string Script, ShaderType Type);

    public static uint CreateShaderProgram(this GL GL, ShaderScript[] shaderScripts)
    {
        // Compile Shader
        List<uint> shaders = [];
        foreach (ShaderScript shaderScript in shaderScripts)
        {
            uint shader = GL.CreateShader(shaderScript.Type);
            GL.ShaderSource(shader, shaderScript.Script);
            GL.CompileShader(shader);
            shaders.Add(shader);
        }
        // Combine Shader Program
        uint shaderProgram = GL.CreateProgram();
        foreach (uint shader in shaders)
            GL.AttachShader(shaderProgram, shader);
        GL.LinkProgram(shaderProgram);
        // Verify
        GL.GetProgram(shaderProgram, GLEnum.LinkStatus, out int success);
        if (success == 0)
            throw new Exception("Shader Program link Failed: " + GL.GetProgramInfoLog(shaderProgram));
        // Clean up
        foreach (uint shader in shaders)
        {
            GL.DetachShader(shaderProgram, shader);
            GL.DeleteShader(shader);
        }
        GL.UseProgram(0);
        return shaderProgram;
    }
}
