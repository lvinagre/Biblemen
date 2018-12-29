using UnityEngine;
using UnityEngine.Serialization;

namespace com.lvinagre.biblemen
{
	/// <summary>
	/// Mana data class.
	/// </summary>
	[System.Serializable]
	public class Mana
	{
		/// <summary>
		/// The amount of mana.
		/// </summary>
		[SerializeField]
		int amount;

		/// <summary>
		/// The date mana was last refreshed.
		/// </summary>
		[SerializeField]
		int refreshDate;

		/// <summary>
		/// Gets or sets the mana amount.
		/// </summary>
		/// <value>The mana amount.</value>
		public int Amount {
			get { return this.amount; }
			set { this.amount = value; }
		}

		/// <summary>
		/// Gets or sets the refresh date.
		/// </summary>
		/// <value>The refresh date to be set.</value>
		public int RefreshDate {
			get { return this.refreshDate; }
			set { this.refreshDate = value; }
		}
	}
}