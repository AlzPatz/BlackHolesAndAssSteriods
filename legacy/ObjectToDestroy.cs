using System;

namespace GameTest
{
	/// <summary>
	/// Summary description for AsteroidToDestroy.
	/// </summary>
	public class ObjectToDestroy
	{
		//here we are simply making a object we can add to the list of ones to destroy
		int IndexNumber;

		public ObjectToDestroy(int Index)
		{
			IndexNumber = Index;	
		}



		//Property
		public int INDEX
		{
			get{return IndexNumber;}
		}
	}
}
